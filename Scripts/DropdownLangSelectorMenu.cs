#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace DevPeixoto.LocalizationUtils.UGUI.CustomComponents
{
    public class DropdownLangSelectorMenu
    {
        [SerializeField] GameObject dropdownPrefab;

        [MenuItem("GameObject/DevPeixoto/Localization Utils/Dropdown Lang Selector - TextMeshPro", isValidateFunction: false, priority = 0)]
        public static void CreateFromHierachyMenu(MenuCommand menuCommand)
        {
            var component = Resources.Load<GameObject>("DropdownLangSelector");

            if (component == null)
                return;

            var parent = Selection.activeGameObject;

            if (menuCommand.context as GameObject == null)
                parent = menuCommand.context as GameObject;

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(component);
            PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

            if (parent != null)
                GameObjectUtility.SetParentAndAlign(instance, parent);

            Undo.RegisterCreatedObjectUndo(instance, "Create Dropdown Lang Selector");
            
            Selection.activeGameObject = instance;
        }
    }
}
#endif