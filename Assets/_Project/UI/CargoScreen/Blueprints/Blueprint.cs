using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

[UxmlElement]
public partial class Blueprint : VisualElement, IDefaultable<Blueprint>
{
    public GameItemData Data => _data;
    public List<BlueprintPart> PartsElements => this.Query<BlueprintPart>().ToList();
    public Dictionary<GameItemData, int> RequiredAmountsMap => _requiredAmountsMap;
    public static Blueprint Default => new(GameItemData.Default);

    private readonly GameItemData _data;
    private Dictionary<GameItemData, int> _requiredAmountsMap = new();


    public Blueprint() { }
    public Blueprint(GameItemData data)
    {
        if (data == null || data.Type != ItemType.Module)
            throw new Exception($"Tried to create a blueprint but is not a module: {data.Name}");

        _data = data;
        data.ModuleBlueprint.Template.CloneTree(this);

        style.flexGrow = 1;
        style.width = Length.Percent(100);
        style.height = Length.Percent(100);

        Build();
    }

    /// <summary>
    /// Adds all the parts to the view: Blueprint -> BlueprintPart[]
    /// </summary>
    public void Build()
    {
        var partElements = this.Query<BlueprintPart>().ToList();

        // Map requirements to dictionary on build
        _requiredAmountsMap = _data.Requirements.ToDictionary(
            requirement => requirement.Item,
            requirement => requirement.Amount
        );

        foreach (var partElement in PartsElements)
        {
            var requirement = _data.Requirements.First(r => r.Item.Name == partElement.PartId);

            partElement.BuildTemplateAndBind(
                requirement.Item,
                requirement.Amount,
                _data.ModuleBlueprint.PartTemplate);
        }
    }
}
