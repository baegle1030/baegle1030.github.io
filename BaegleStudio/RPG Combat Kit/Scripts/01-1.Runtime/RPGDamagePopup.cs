using UnityEngine;

public static class RPGDamagePopup
{
    public static void Show(
        Vector3 position,
        string text)
    {
        Debug.Log(
            $"Damage Popup : {text}"
        );
    }
}