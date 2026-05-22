using UnityEditor;
using UnityEngine;


/// <summary>
/// Modifier d'un ancien projet fait par moi. Maxime Dupuis
/// Script pour organisation des gameobjects dans la hierarchy.
/// </summary>
[InitializeOnLoad]
public static class BoldHierarchyObjects
{
    static BoldHierarchyObjects()
    {
        EditorApplication.hierarchyWindowItemOnGUI += OnHierarchyGUI;
    }

    private static void OnHierarchyGUI(int instanceID, Rect selectionRect)
    {
        GameObject obj = EditorUtility.EntityIdToObject(instanceID) as GameObject;
        if (obj == null) return;

        Color color;
        var alignement = TextAnchor.MiddleCenter;
        switch (obj.tag)
        {
            case "Header":
                color = Color.black;
                alignement = TextAnchor.MiddleCenter;
                break;
            case "Important":
                color = Color.darkGreen;
                alignement = TextAnchor.UpperLeft;
                break;
            case "Object":
                color = Color.darkBlue;
                alignement = TextAnchor.UpperLeft;
                break;
            case "Objective":
                color = Color.darkRed;
                alignement = TextAnchor.UpperLeft;
                break;
            default:
                return;
        }

        EditorGUI.DrawRect(selectionRect, color);

        var style = new GUIStyle(EditorStyles.label)
        {
            fontStyle = FontStyle.Bold,
            alignment = alignement,
        };

        EditorGUI.LabelField(selectionRect, $"{obj.name}", style);
    }
}
