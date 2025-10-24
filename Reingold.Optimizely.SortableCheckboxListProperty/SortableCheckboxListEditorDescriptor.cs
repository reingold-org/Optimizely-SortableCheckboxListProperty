using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;

namespace Reingold.Optimizely.SortableCheckboxListProperty;

[EditorDescriptorRegistration(TargetType = typeof(IList<string>), UIHint = Constants.UIHint)]
public class SortableCheckboxListEditorDescriptor : EditorDescriptor
{
    public SortableCheckboxListEditorDescriptor()
    {
        ClientEditingClass = Constants.ClientEditingClass;
    }

    public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
    {
        base.ModifyMetadata(metadata, attributes);
        var selectionFactoryAttribute = attributes.OfType<SortableCheckboxListSelectionFactoryAttribute>().FirstOrDefault();
        
        if (selectionFactoryAttribute != null)
        {
            SelectionFactoryType = selectionFactoryAttribute.FactoryType;
        }
    }
}