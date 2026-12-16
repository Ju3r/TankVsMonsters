mergeInto(LibraryManager.library, {
    TvmConnect: function () {
        var send = function (method, value) {
            SendMessage("TankVsMonstersStore", method, value || "");
        };

        var store = {
            pending: new Map(),
            consuming: new Set(),
            busy: false,
            scheduled: false,
            latest: null,
            confirmed: null,
            delay: 0,
            products: new Set(),
            send: send
        };

        Module["tvmStore"] = store;

        store.consume = function () {
            if (!store.confirmed) return;
            var receipts = JSON.parse(store.confirmed)._receipts || [];

            store.pending.forEach(function (product, token) {
                if (receipts.indexOf(token) < 0 || store.consuming.has(token)) return;
                store.consuming.add(token);
                Promise.resolve().then(function () {
                    return store.payments.consumePurchase(token);
                }).then(function () {
                    store.pending.delete(token);
                    store.consuming.delete(token);
                    if (!store.pending.size) send("OnSync", "ok");
                }).catch(function () {
                    store.consuming.delete(token);
                    send("OnSync", "pending");
                    setTimeout(store.consume, 30000);
                });
            });
        };

        store.order = function (order) {
            if (!order || !order.purchaseToken || !order.productID) return;
            if (store.pending.has(order.purchaseToken)) return;
            store.pending.set(order.purchaseToken, order.productID);
            send("OnTransaction", order.productID + "|" + order.purchaseToken);
            store.consume();
        };

        store.flush = function () {
            if (store.busy || store.scheduled || !store.latest || !store.player) return;
            store.scheduled = true;
            setTimeout(function () {
                store.scheduled = false;
                store.busy = true;
                var snapshot = store.latest;
                store.latest = null;
                Promise.resolve().then(function () {
                    return store.player.setData({ tankVsMonsters: snapshot }, true);
                }).then(function () {
                    store.confirmed = snapshot;
                    store.delay = 3500;
                    send("OnSync", "ok");
                    store.consume();
                }).catch(function () {
                    store.latest = store.latest || snapshot;
                    store.delay = Math.min(30000, Math.max(4000, store.delay * 2));
                    send("OnSync", "retry");
                }).then(function () {
                    store.busy = false;
                    store.flush();
                });
            }, store.delay);
        };

        Promise.resolve().then(function () {
            return ysdk.getPlayer();
        }).then(function (player) {
            store.player = player;
            return player.getData(["tankVsMonsters"]);
        }).then(function (data) {
            store.confirmed = data.tankVsMonsters || "";
            send("OnLoaded", store.confirmed);
            store.modern = !!(ysdk.payments && ysdk.payments.getCatalog);
            return store.modern ? ysdk.payments : ysdk.getPayments();
        }).then(function (payments) {
            store.payments = payments;
            function recover() {
                Promise.resolve().then(function () {
                    return payments.getPurchases();
                }).then(function (orders) {
                    orders.forEach(store.order);
                }).catch(function () {
                    setTimeout(recover, 30000);
                });
            }
            recover();
            return payments.getCatalog();
        }).then(function (catalog) {
            catalog.forEach(function (product) {
                if (!product.price || !product.id) return;
                store.products.add(product.id);
                send("OnProduct", product.id + "|" + product.price);
            });
        }).catch(function () {
            send("OnOffline", "");
        });
    },

    TvmSave: function (json) {
        var store = Module["tvmStore"];
        store.latest = UTF8ToString(json);
        store.flush();
    },

    TvmInterstitial: function () {
        var finished = false;
        var opened = false;
        var timer = setTimeout(function () { finish(false); }, 10000);

        function finish(shown) {
            if (finished) return;
            finished = true;
            clearTimeout(timer);
            SendMessage("TankVsMonstersStore", "OnInterstitialEnd", shown ? "shown" : "unavailable");
            if (typeof FocusGame === "function") FocusGame();
        }

        function fail() {
            finish(opened);
        }

        try {
            var request = ysdk.adv.showFullscreenAdv({
                callbacks: {
                    onOpen: function () {
                        opened = true;
                        clearTimeout(timer);
                    },
                    onClose: function (wasShown) {
                        finish(wasShown === true || opened);
                    },
                    onOffline: fail,
                    onError: fail
                }
            });
            if (request && typeof request.catch === "function") request.catch(fail);
        } catch (error) {
            fail();
        }
    },

    TvmBuy: function (product) {
        var store = Module["tvmStore"];
        var id = UTF8ToString(product);

        Promise.resolve().then(function () {
            if (!store.products.has(id)) throw new Error("Missing product");
            return store.payments.purchase(store.modern ? { id: id } : id);
        }).then(function (order) {
            store.order(order);
            store.send("OnPaymentEnd", "ok");
        }).catch(function () {
            store.send("OnPaymentEnd", "cancel");
        }).then(function () {
            if (typeof FocusGame === "function") FocusGame();
        });
    }
});
