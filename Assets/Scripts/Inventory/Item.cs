using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public enum ItemType
    {
        weapon,
        ammo,
        consumable,
        armor
    }

    public enum ArmorType
    {
        head,
        torso,
        legs,
        feet,
        hands
    }

    [Tooltip("Define item type.")]
    public ItemType itemType; 
    [HideInInspector] public ArmorType armorType; 
    public GameObject equipPrefab;
    public GameObject dropPrefab;
    public GameObject displayPrefab;


    [CustomEditor(typeof(Item))]
    public class Item_editor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            var script = (Item)target;
                    
            if (script.itemType == ItemType.armor)
            {
                script.armorType = (ArmorType)EditorGUILayout.EnumPopup("Armor Type: ", script.armorType);
            }
        } 
    }
}
