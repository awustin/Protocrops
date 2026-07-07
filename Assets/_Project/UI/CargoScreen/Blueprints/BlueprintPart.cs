using UnityEngine.UIElements;

public enum BlueprintPartState
{
    Unknown,
    Missing,
    Available
}

[UxmlElement]
public partial class BlueprintPart : VisualElement
{
    public GameItemData Data => _data;
    public BlueprintPartState State => _state;
    [UxmlAttribute] public string PartId;

    private GameItemData _data;
    private BlueprintPartState _state = BlueprintPartState.Unknown;
    private Label _partNameElement;
    private Label _qtyElement;
    private VisualElement _imageElement;

    public BlueprintPart()
    {
        AddToClassList("blueprint__part");
    }

    /// <summary>
    /// Binds this visual element to its data source.
    /// </summary>
    public void BuildTemplateAndBind(GameItemData gameItemData, int requiredAmount, VisualTreeAsset template)
    {
        _data = gameItemData;
        template.CloneTree(this);

        _imageElement ??= this.Q<VisualElement>("Image");
        var infoSection = this.Q<VisualElement>("InfoSection");

        _partNameElement ??= infoSection.Q<Label>("Name");
        _qtyElement ??= infoSection.Q<Label>("Qty");
    
        _imageElement.style.backgroundImage = gameItemData.PartBlueprint.Texture;
        _qtyElement.text = $"{requiredAmount}";
        _partNameElement.text = gameItemData.DisplayName;

        SetState(BlueprintPartState.Missing);
    }

    public void SetState(BlueprintPartState state)
    {
        if (_state == state)
            return;

        _imageElement?.RemoveFromClassList("blueprint__part--unknown");
        _imageElement?.RemoveFromClassList("blueprint__part--missing");
        _imageElement?.RemoveFromClassList("blueprint__part--available");

        _state = state;

        switch (_state)
        {
            case BlueprintPartState.Unknown:
                _imageElement?.AddToClassList("blueprint__part--unknown");
                break;

            case BlueprintPartState.Missing:
                _imageElement?.AddToClassList("blueprint__part--missing");
                break;

            case BlueprintPartState.Available:
                _imageElement?.AddToClassList("blueprint__part--available");
                break;
        }
    }
}