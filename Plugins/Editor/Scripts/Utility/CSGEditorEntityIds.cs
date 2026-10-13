using UnityEditor;

public static class CSGEditorEntityIds
{
	public static UnityEngine.Object ObjectFromInt(int id) { return EditorUtility.EntityIdToObject(CSGEntityIds.FromInt(id)); }
}
