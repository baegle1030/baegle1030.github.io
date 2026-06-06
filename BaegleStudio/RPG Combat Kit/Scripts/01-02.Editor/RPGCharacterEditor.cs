using UnityEditor;

[CustomEditor(typeof(RPGCharacter))]
public class RPGCharacterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        RPGCharacter character =
            (RPGCharacter)target;

        EditorGUILayout.Space();

        EditorGUILayout.HelpBox(
            $"Level : {character.level}\n" +
            $"HP : {character.currentHealth}",
            MessageType.Info
        );
    }
}