using System;
using System.Collections.Generic;
using TankVsMonsters.Enums;
using UnityEngine;

namespace TankVsMonsters.Conveyors
{
    [Serializable]
    public class ConveyorBulletOrder
    {
        public const string OrderFieldName = nameof(_order);

        [SerializeField] private List<GameColor> _order = new();

        public List<GameColor> BuildOrder()
        {
            return new List<GameColor>(_order ?? new List<GameColor>());
        }

        public void SetOrder(IList<GameColor> order)
        {
            _order = order == null ? new List<GameColor>() : new List<GameColor>(order);
        }
    }
}