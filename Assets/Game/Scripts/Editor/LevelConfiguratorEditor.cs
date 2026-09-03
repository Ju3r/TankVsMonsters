using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

[CustomEditor(typeof(LevelConfigurator))]
public class LevelConfiguratorEditor : Editor
{
    private const float BlockWidth = 22f;
    private const float BlockHeight = 18f;
    private const float BlockGap = 2f;
    private const float StripPadding = 24f;
    private const int BlockFontSize = 9;

    private const float ListButtonWidth = 22f;
    private const float ListButtonGap = 2f;
    private const float ListElementVerticalPadding = 2f;

    private const string CountsHeader = "Монстры (считаются из ленты автоматически)";
    private const string CountsFormat = "Red: {0}    Blue: {1}    Yellow: {2}    Green: {3}    Всего: {4}";

    private const string OrderHeader = "Очередность монстров";
    private const string AddButtonFormat = "+ {0}";
    private const string RemoveLastLabel = "Удалить последнего";
    private const string ShuffleLabel = "Перемешать";
    private const string ClearLabel = "Очистить";
    private const string ListFoldoutLabel = "Точное редактирование (список)";

    private const string ClickToRemoveHint = "Клик по квадратику в ленте удаляет монстра из очереди.";
    private const string EmptyStripHint = "Лента пустая. Добавьте монстров цветными кнопками ниже.";

    private const string TankSectionHeader = "Танки";
    private const string TankOrderHeader = "Очередность танков";
    private const string TankCountFormat = "Монстров/танк: {0}. Ожидаемые танки: Red: {1}    Blue: {2}    Yellow: {3}    Green: {4}    Всего: {5}";
    private const string TankEmptyStripHint = "Танки ещё не сгенерированы. Нажмите «Регенерировать всё».";

    private const string ConveyorCountLabel = "Количество конвейеров";
    private const string ConveyorOrderHeaderFormat = "Конвейер {0}";
    private const string ConveyorEmptyStripHint = "На этом конвейере пока нет пуль.";
    private const string MissingConveyorOrderHint = "Лента этого конвейера ещё не создана. Нажмите «Регенерировать всё».";

    private const string RegenerateAllLabel = "Регенерировать всё";
    private const string MonsterOrderChangedHint = "Список монстров изменён. Нажмите «Регенерировать всё», чтобы пересчитать танки и пули.";
    private const string InvalidMonsterCountPrefix = "Неверное количество монстров — танки не могут быть рассчитаны верно: ";
    private const string InvalidMonsterCountSuffix = ". Количество монстров каждого цвета должно быть кратно ";
    private const string TankCompositionMismatchHint = "Состав танков не соответствует количеству монстров. Нажмите «Регенерировать всё».";
    private const string BulletCompositionMismatchHint = "Состав общей ленты пуль не соответствует количеству монстров. Нажмите «Регенерировать всё».";
    private const string ConveyorCompositionMismatchHint = "Состав пуль на конвейерах не соответствует общей ленте. Нажмите «Регенерировать всё».";
    private const string ConveyorCountMismatchHint = "Количество лент конвейеров не соответствует указанному количеству. Нажмите «Регенерировать всё».";
    private const string SceneMovementHint = "Drag-and-drop отключён. Перемещайте элементы кнопками в списке.";

    private const float LuminanceThreshold = 0.55f;
    private const float LuminanceRedWeight = 0.299f;
    private const float LuminanceGreenWeight = 0.587f;
    private const float LuminanceBlueWeight = 0.114f;

    private readonly Color RedBlockColor = new(0.92f, 0.32f, 0.32f);
    private readonly Color BlueBlockColor = new(0.30f, 0.55f, 0.95f);
    private readonly Color YellowBlockColor = new(1.00f, 0.85f, 0.25f);
    private readonly Color GreenBlockColor = new(0.35f, 0.80f, 0.40f);
    private readonly Color UnknownBlockColor = Color.gray;

    private SerializedProperty _monsterOrder;
    private SerializedProperty _tankOrder;
    private SerializedProperty _bulletOrder;
    private SerializedProperty _conveyorCount;
    private SerializedProperty _conveyorBulletOrders;

    private ReorderableList _tankList;
    private ReorderableList _bulletList;
    private readonly List<ReorderableList> _conveyorLists = new();
    private readonly List<bool> _conveyorListFoldouts = new();

    private bool _editAsList;
    private bool _editTanksAsList;
    private bool _editBulletsAsList;
    private GUIStyle _blockLabelStyle;

    private LevelConfigurator Config => (LevelConfigurator)target;

    private void OnEnable()
    {
        _monsterOrder = serializedObject.FindProperty(LevelConfigurator.MonsterOrderFieldName);
        _tankOrder = serializedObject.FindProperty(LevelConfigurator.TankOrderFieldName);
        _bulletOrder = serializedObject.FindProperty(LevelConfigurator.BulletOrderFieldName);
        _conveyorCount = serializedObject.FindProperty(LevelConfigurator.ConveyorCountFieldName);
        _conveyorBulletOrders = serializedObject.FindProperty(LevelConfigurator.ConveyorBulletOrdersFieldName);

        _tankList = CreateFixedList(_tankOrder, TankOrderHeader, conveyorIndex: -1);

        RebuildConveyorLists();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawMonsterSection();

        EditorGUILayout.Space();
        EditorGUILayout.Space();
        EditorGUILayout.Separator();
        EditorGUILayout.Space();

        DrawTankSection();

        EditorGUILayout.Space();
        EditorGUILayout.Space();
        EditorGUILayout.Separator();
        EditorGUILayout.Space();

        DrawBulletSection();

        serializedObject.ApplyModifiedProperties();
    }

    #region Monsters

    private void DrawMonsterSection()
    {
        EditorGUILayout.LabelField(CountsHeader, EditorStyles.boldLabel);

        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.LabelField(string.Format(
                CountsFormat,
                CountInOrder(_monsterOrder, GameColor.Red).ToString(),
                CountInOrder(_monsterOrder, GameColor.Blue).ToString(),
                CountInOrder(_monsterOrder, GameColor.Yellow).ToString(),
                CountInOrder(_monsterOrder, GameColor.Green).ToString(),
                _monsterOrder.arraySize.ToString()));
        }

        EditorGUILayout.LabelField(OrderHeader, EditorStyles.boldLabel);

        DrawMonsterStrip();

        EditorGUILayout.Space();

        EditorGUILayout.BeginHorizontal();
        DrawAddButton(GameColor.Red);
        DrawAddButton(GameColor.Blue);
        DrawAddButton(GameColor.Yellow);
        DrawAddButton(GameColor.Green);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button(RemoveLastLabel))
            RemoveLast();

        if (GUILayout.Button(ShuffleLabel))
            ShuffleOrder(_monsterOrder);

        if (GUILayout.Button(ClearLabel))
            _monsterOrder.ClearArray();

        EditorGUILayout.EndHorizontal();

        _editAsList = EditorGUILayout.Foldout(_editAsList, ListFoldoutLabel, toggleOnLabelClick: true);

        if (_editAsList)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(_monsterOrder, includeChildren: true);
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.HelpBox(ClickToRemoveHint, MessageType.None);
    }

    private void DrawMonsterStrip()
    {
        int count = _monsterOrder.arraySize;

        if (count == 0)
        {
            EditorGUILayout.HelpBox(EmptyStripHint, MessageType.Warning);
            return;
        }

        List<Rect> blocks = GetStripRects(count);
        Event e = Event.current;

        for (int i = 0; i < count; i++)
        {
            GameColor color = (GameColor)_monsterOrder.GetArrayElementAtIndex(i).intValue;

            DrawBlock(blocks[i], color, i + 1);

            if (e.type == EventType.MouseDown && e.button == 0 && blocks[i].Contains(e.mousePosition))
            {
                _monsterOrder.DeleteArrayElementAtIndex(i);
                e.Use();
                GUI.changed = true;
                return;
            }
        }
    }

    private void DrawAddButton(GameColor color)
    {
        Color previous = GUI.backgroundColor;
        GUI.backgroundColor = GetUnityColor(color);

        if (GUILayout.Button(string.Format(AddButtonFormat, color.ToString())))
        {
            int index = _monsterOrder.arraySize;
            _monsterOrder.InsertArrayElementAtIndex(index);
            _monsterOrder.GetArrayElementAtIndex(index).intValue = (int)color;
        }

        GUI.backgroundColor = previous;
    }

    private void RemoveLast()
    {
        if (_monsterOrder.arraySize > 0)
            _monsterOrder.DeleteArrayElementAtIndex(_monsterOrder.arraySize - 1);
    }

    #endregion

    #region Tanks

    private void DrawTankSection()
    {
        EditorGUILayout.LabelField(TankSectionHeader, EditorStyles.boldLabel);

        DrawTankCounts();
        DrawInvalidMonsterWarning();
        DrawDerivedOrderWarning();

        if (IsTankCompositionMismatched())
            EditorGUILayout.HelpBox(TankCompositionMismatchHint, MessageType.Warning);

        EditorGUILayout.LabelField(TankOrderHeader, EditorStyles.boldLabel);
        DrawPreviewStrip(GetColors(_tankOrder), TankEmptyStripHint, MessageType.Warning);

        EditorGUILayout.Space();

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button(ShuffleLabel))
            ShuffleOrder(_tankOrder);

        if (GUILayout.Button(RegenerateAllLabel))
            RegenerateAll();

        EditorGUILayout.EndHorizontal();

        _editTanksAsList = EditorGUILayout.Foldout(_editTanksAsList, ListFoldoutLabel, toggleOnLabelClick: true);

        if (_editTanksAsList)
        {
            EditorGUI.indentLevel++;
            _tankList.DoLayoutList();
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.HelpBox(SceneMovementHint, MessageType.None);
    }

    private void DrawTankCounts()
    {
        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.LabelField(string.Format(
                TankCountFormat,
                LevelConfigurator.MonstersPerTank.ToString(),
                GetTargetTankCount(GameColor.Red).ToString(),
                GetTargetTankCount(GameColor.Blue).ToString(),
                GetTargetTankCount(GameColor.Yellow).ToString(),
                GetTargetTankCount(GameColor.Green).ToString(),
                GetTotalTankCount().ToString()));
        }
    }

    private void DrawInvalidMonsterWarning()
    {
        List<GameColor> invalid = GetInvalidMonsterColors();

        if (invalid.Count == 0)
            return;

        List<string> parts = new();

        foreach (GameColor color in invalid)
            parts.Add($"{color}: {CountMonsterOrder(color)}");

        EditorGUILayout.HelpBox(
            InvalidMonsterCountPrefix +
            string.Join(", ", parts) +
            InvalidMonsterCountSuffix +
            LevelConfigurator.MonstersPerTank +
            ".",
            MessageType.Warning);
    }

    private void DrawDerivedOrderWarning()
    {
        if (IsMonsterOrderChanged())
            EditorGUILayout.HelpBox(MonsterOrderChangedHint, MessageType.Warning);
    }

    #endregion

    #region Bullets

    private void DrawBulletSection()
    {
        DrawConveyorCountField();

        if (IsBulletCompositionMismatched())
            EditorGUILayout.HelpBox(BulletCompositionMismatchHint, MessageType.Warning);

        if (IsConveyorCountMismatched())
        {
            EditorGUILayout.HelpBox(ConveyorCountMismatchHint, MessageType.Warning);
        }
        else if (IsConveyorCompositionMismatched())
        {
            EditorGUILayout.HelpBox(ConveyorCompositionMismatchHint, MessageType.Warning);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Ленты пуль конвейеров", EditorStyles.boldLabel);

        DrawConveyorBulletOrders();
    }

    private void DrawConveyorCountField()
    {
        EditorGUI.BeginChangeCheck();
        EditorGUILayout.PropertyField(_conveyorCount, new GUIContent(ConveyorCountLabel));

        if (EditorGUI.EndChangeCheck() || _conveyorCount.intValue < 1)
            _conveyorCount.intValue = Mathf.Max(1, _conveyorCount.intValue);
    }

    private void DrawConveyorBulletOrders()
    {
        EnsureConveyorListCache();

        int configuredCount = GetConfiguredConveyorCount();

        for (int conveyorIndex = 0; conveyorIndex < configuredCount; conveyorIndex++)
        {
            EditorGUILayout.LabelField(string.Format(ConveyorOrderHeaderFormat, (conveyorIndex + 1).ToString()), EditorStyles.boldLabel);

            if (conveyorIndex >= _conveyorBulletOrders.arraySize)
            {
                EditorGUILayout.HelpBox(MissingConveyorOrderHint, MessageType.Warning);

                continue;
            }

            SerializedProperty order = GetConveyorOrderProperty(conveyorIndex);

            if (order == null || _conveyorLists[conveyorIndex] == null)
            {
                EditorGUILayout.HelpBox(MissingConveyorOrderHint, MessageType.Warning);

                continue;
            }

            DrawPreviewStrip(GetColors(order), ConveyorEmptyStripHint, MessageType.None);

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button(ShuffleLabel))
                ShuffleOrder(order);

            EditorGUILayout.EndHorizontal();

            _conveyorListFoldouts[conveyorIndex] = EditorGUILayout.Foldout(_conveyorListFoldouts[conveyorIndex], ListFoldoutLabel, toggleOnLabelClick: true);

            if (_conveyorListFoldouts[conveyorIndex])
            {
                EditorGUI.indentLevel++;
                _conveyorLists[conveyorIndex].DoLayoutList();
                EditorGUI.indentLevel--;
            }
        }
    }

    #endregion

    #region Fixed Lists

    private ReorderableList CreateFixedList(SerializedProperty property, string header, int conveyorIndex)
    {
        bool canMoveBetweenConveyors = conveyorIndex >= 0;

        ReorderableList list = new(
            serializedObject,
            property,
            draggable: false,
            displayHeader: true,
            displayAddButton: false,
            displayRemoveButton: false);

        list.elementHeight = EditorGUIUtility.singleLineHeight + ListElementVerticalPadding * 2f;

        list.drawHeaderCallback = rect =>
        {
            EditorGUI.LabelField(rect, header);
        };

        list.drawElementCallback = (rect, index, isActive, isFocused) =>
        {
            DrawFixedListElement(property, rect, index, conveyorIndex, canMoveBetweenConveyors);
        };

        return list;
    }

    private void DrawFixedListElement(SerializedProperty property, Rect rect, int index, int conveyorIndex, bool canMoveBetweenConveyors)
    {
        if (index < 0 || index >= property.arraySize)
            return;

        rect.y += ListElementVerticalPadding;
        rect.height = EditorGUIUtility.singleLineHeight;

        int buttonCount = canMoveBetweenConveyors ? 4 : 2;
        float controlsWidth = buttonCount * ListButtonWidth + (buttonCount - 1) * ListButtonGap;

        Rect valueRect = new(
            rect.x,
            rect.y,
            Mathf.Max(0f, rect.width - controlsWidth - ListButtonGap),
            rect.height);

        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUI.PropertyField(valueRect, property.GetArrayElementAtIndex(index), GUIContent.none);
        }

        float buttonX = rect.xMax - ListButtonWidth;

        if (canMoveBetweenConveyors && conveyorIndex < GetConfiguredConveyorCount() - 1)
        {
            if (GUI.Button(GetListButtonRect(buttonX, rect.y), new GUIContent("→", "Переместить на следующий конвейер")))
            {
                MoveBetweenConveyors(index, conveyorIndex, conveyorIndex + 1);
                return;
            }

            buttonX -= ListButtonWidth + ListButtonGap;
        }

        if (canMoveBetweenConveyors && conveyorIndex > 0)
        {
            if (GUI.Button(GetListButtonRect(buttonX, rect.y), new GUIContent("←", "Переместить на предыдущий конвейер")))
            {
                MoveBetweenConveyors(index, conveyorIndex, conveyorIndex - 1);
                return;
            }

            buttonX -= ListButtonWidth + ListButtonGap;
        }

        if (index < property.arraySize - 1)
        {
            if (GUI.Button(GetListButtonRect(buttonX, rect.y), new GUIContent("▼", "Переместить вниз")))
            {
                MoveInsideList(property, index, index + 1);
                return;
            }
        }

        buttonX -= ListButtonWidth + ListButtonGap;

        if (index > 0)
        {
            if (GUI.Button(GetListButtonRect(buttonX, rect.y), new GUIContent("▲", "Переместить вверх")))
            {
                MoveInsideList(property, index, index - 1);
            }
        }
    }

    private Rect GetListButtonRect(float x, float y)
    {
        return new Rect(x, y, ListButtonWidth, EditorGUIUtility.singleLineHeight);
    }

    private void MoveInsideList(SerializedProperty property, int from, int to)
    {
        if (from < 0 || to < 0 || from >= property.arraySize || to >= property.arraySize)
            return;

        property.MoveArrayElement(from, to);
        serializedObject.ApplyModifiedProperties();
        serializedObject.Update();

        GUI.changed = true;
        GUIUtility.ExitGUI();
    }

    private void MoveBetweenConveyors(int sourceIndex, int sourceConveyorIndex, int destinationConveyorIndex)
    {
        SerializedProperty source = GetConveyorOrderProperty(sourceConveyorIndex);
        SerializedProperty destination = GetConveyorOrderProperty(destinationConveyorIndex);

        if (source == null || destination == null || sourceIndex < 0 || sourceIndex >= source.arraySize)
            return;

        int color = source.GetArrayElementAtIndex(sourceIndex).intValue;

        source.DeleteArrayElementAtIndex(sourceIndex);
        destination.InsertArrayElementAtIndex(destination.arraySize);
        destination.GetArrayElementAtIndex(destination.arraySize - 1).intValue = color;

        serializedObject.ApplyModifiedProperties();
        serializedObject.Update();

        GUI.changed = true;
        GUIUtility.ExitGUI();
    }

    private void RebuildConveyorLists()
    {
        _conveyorLists.Clear();
        _conveyorListFoldouts.Clear();

        if (_conveyorBulletOrders == null)
            return;

        for (int i = 0; i < _conveyorBulletOrders.arraySize; i++)
        {
            SerializedProperty order = GetConveyorOrderProperty(i);
            int conveyorIndex = i;

            _conveyorLists.Add(
                order == null
                    ? null
                    : CreateFixedList(order, string.Format(ConveyorOrderHeaderFormat, (conveyorIndex + 1).ToString()), conveyorIndex));

            _conveyorListFoldouts.Add(false);
        }
    }

    private void EnsureConveyorListCache()
    {
        if (_conveyorLists.Count != _conveyorBulletOrders.arraySize)
            RebuildConveyorLists();
    }

    private SerializedProperty GetConveyorOrderProperty(int conveyorIndex)
    {
        if (_conveyorBulletOrders == null || conveyorIndex < 0 || conveyorIndex >= _conveyorBulletOrders.arraySize)
            return null;

        SerializedProperty conveyor = _conveyorBulletOrders.GetArrayElementAtIndex(conveyorIndex);

        return conveyor.FindPropertyRelative(ConveyorBulletOrder.OrderFieldName);
    }

    #endregion

    #region Regeneration And Validation

    private void RegenerateAll()
    {
        serializedObject.ApplyModifiedProperties();

        Undo.RecordObject(Config, "Regenerate Tanks And Bullets");
        Config.RegenerateDerivedOrders();
        EditorUtility.SetDirty(Config);

        serializedObject.Update();

        _tankList = CreateFixedList(_tankOrder, TankOrderHeader, conveyorIndex: -1);

        RebuildConveyorLists();

        GUI.changed = true;
    }

    private bool IsMonsterOrderChanged()
    {
        int currentHash = LevelConfigurator.CalculateMonsterOrderHash(GetColors(_monsterOrder));

        return Config.HasGeneratedDerivedOrders == false || Config.GeneratedOrdersMonsterHash != currentHash;
    }

    private bool IsTankCompositionMismatched()
    {
        Dictionary<GameColor, int> actual = CreateEmptyColorCounts();

        foreach (GameColor color in GetColors(_tankOrder))
            actual[color]++;

        foreach (GameColor color in AllColors())
        {
            if (actual[color] != GetTargetTankCount(color))
                return true;
        }

        return false;
    }

    private bool IsBulletCompositionMismatched()
    {
        Dictionary<GameColor, int> actual = CreateEmptyColorCounts();

        foreach (GameColor color in GetColors(_bulletOrder))
            actual[color]++;

        foreach (GameColor color in AllColors())
        {
            if (actual[color] != CountMonsterOrder(color))
                return true;
        }

        return false;
    }

    private bool IsConveyorCountMismatched()
    {
        return _conveyorBulletOrders.arraySize != GetConfiguredConveyorCount();
    }

    private bool IsConveyorCompositionMismatched()
    {
        Dictionary<GameColor, int> actual = CreateEmptyColorCounts();

        for (int conveyorIndex = 0; conveyorIndex < _conveyorBulletOrders.arraySize; conveyorIndex++)
        {
            SerializedProperty order = GetConveyorOrderProperty(conveyorIndex);

            if (order == null)
                continue;

            foreach (GameColor color in GetColors(order))
                actual[color]++;
        }

        foreach (GameColor color in AllColors())
        {
            if (actual[color] != CountMonsterOrder(color))
                return true;
        }

        return false;
    }

    private int GetConfiguredConveyorCount()
    {
        return Mathf.Max(1, _conveyorCount.intValue);
    }

    private Dictionary<GameColor, int> CreateEmptyColorCounts()
    {
        Dictionary<GameColor, int> counts = new();

        foreach (GameColor color in AllColors())
            counts[color] = 0;

        return counts;
    }

    #endregion

    #region Shared

    private void DrawPreviewStrip(List<GameColor> colors, string emptyHint, MessageType emptyHintType)
    {
        if (colors.Count == 0)
        {
            EditorGUILayout.HelpBox(emptyHint, emptyHintType);
            return;
        }

        List<Rect> blocks = GetStripRects(colors.Count);

        for (int i = 0; i < colors.Count; i++)
            DrawBlock(blocks[i], colors[i], i + 1);
    }

    private List<GameColor> GetColors(SerializedProperty property)
    {
        List<GameColor> colors = new(property.arraySize);

        for (int i = 0; i < property.arraySize; i++)
            colors.Add((GameColor)property.GetArrayElementAtIndex(i).intValue);

        return colors;
    }

    private void SetColors(SerializedProperty property, List<GameColor> colors)
    {
        property.arraySize = colors.Count;

        for (int i = 0; i < colors.Count; i++)
            property.GetArrayElementAtIndex(i).intValue = (int)colors[i];
    }

    private void ShuffleOrder(SerializedProperty property)
    {
        List<GameColor> colors = GetColors(property);
        Shuffle(colors);
        SetColors(property, colors);
    }

    private void Shuffle(List<GameColor> colors)
    {
        System.Random random = new();

        for (int i = colors.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (colors[i], colors[j]) = (colors[j], colors[i]);
        }
    }

    private int CountInOrder(SerializedProperty property, GameColor color)
    {
        int count = 0;

        for (int i = 0; i < property.arraySize; i++)
        {
            if (property.GetArrayElementAtIndex(i).intValue == (int)color)
                count++;
        }

        return count;
    }

    private int CountMonsterOrder(GameColor color) { return CountInOrder(_monsterOrder, color); }

    private int GetTargetTankCount(GameColor color) { return CountMonsterOrder(color) / LevelConfigurator.MonstersPerTank; }

    private int GetTotalTankCount()
    {
        int total = 0;

        foreach (GameColor color in AllColors())
            total += GetTargetTankCount(color);

        return total;
    }

    private List<GameColor> GetInvalidMonsterColors()
    {
        List<GameColor> invalid = new();

        foreach (GameColor color in AllColors())
        {
            if (CountMonsterOrder(color) % LevelConfigurator.MonstersPerTank != 0)
                invalid.Add(color);
        }

        return invalid;
    }

    private List<Rect> GetStripRects(int count)
    {
        float viewWidth = EditorGUIUtility.currentViewWidth - StripPadding;

        int perRow = Mathf.Max(1, Mathf.FloorToInt(viewWidth / BlockWidth));
        int rows = Mathf.Max(1, Mathf.CeilToInt((float)count / perRow));

        Rect strip = GUILayoutUtility.GetRect(viewWidth, rows * (BlockHeight + BlockGap));

        List<Rect> rects = new(count);

        for (int i = 0; i < count; i++)
        {
            int row = i / perRow;
            int col = i % perRow;

            rects.Add(new Rect(strip.x + col * BlockWidth, strip.y + row * (BlockHeight + BlockGap), BlockWidth - BlockGap, BlockHeight));
        }

        return rects;
    }

    private void DrawBlock(Rect rect, GameColor color, int number)
    {
        Color fill = GetUnityColor(color);

        EditorGUI.DrawRect(rect, fill);

        _blockLabelStyle ??= new GUIStyle(EditorStyles.miniLabel)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = BlockFontSize
        };

        _blockLabelStyle.normal.textColor = GetContrastColor(fill);

        GUI.Label(rect, number.ToString(), _blockLabelStyle);
    }

    private IEnumerable<GameColor> AllColors()
    {
        yield return GameColor.Red;
        yield return GameColor.Blue;
        yield return GameColor.Yellow;
        yield return GameColor.Green;
    }

    private Color GetUnityColor(GameColor color)
    {
        return color switch
        {
            GameColor.Red => RedBlockColor,
            GameColor.Blue => BlueBlockColor,
            GameColor.Yellow => YellowBlockColor,
            GameColor.Green => GreenBlockColor,
            _ => UnknownBlockColor
        };
    }

    private Color GetContrastColor(Color color)
    {
        float luminance = LuminanceRedWeight * color.r + LuminanceGreenWeight * color.g + LuminanceBlueWeight * color.b;

        return luminance > LuminanceThreshold ? Color.black : Color.white;
    }

    #endregion
}
