using Content.Shared.Body;
using Content.Shared.Humanoid;

// ReSharper disable once CheckNamespace
namespace Content.Server._Starlight.Medical.Surgery;

/// <summary>
/// Cинхронизация видимости слоя с реальным наличием органа.
/// ситуация такова  OrganVisualization есть не у всех органов
/// поэтому после извлечения кибер органа слой оставался в пермонентно скрытым
/// </summary>
public sealed partial class OrganSystem
{
    [SubscribeLocalEvent]
    private void OnVisualOrganInserted(Entity<VisualOrganComponent> ent, ref OrganGotInsertedEvent args)
    {
        if (!HasComp<HumanoidProfileComponent>(args.Target))
            return;

        if (ent.Comp.Layer is HumanoidVisualLayers layer)
            _sunriseBody.SetLayersVisibility(args.Target, [layer], true);
    }

    [SubscribeLocalEvent]
    private void OnVisualOrganRemoved(Entity<VisualOrganComponent> ent, ref OrganGotRemovedEvent args)
    {
        if (!HasComp<HumanoidProfileComponent>(args.Target))
            return;

        if (ent.Comp.Layer is HumanoidVisualLayers layer)
            _sunriseBody.SetLayersVisibility(args.Target, [layer], false);
    }
}
