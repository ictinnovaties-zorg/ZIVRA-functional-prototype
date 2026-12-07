using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

[System.Serializable]
public class KeyPressedEvent : UnityEvent<string> { }

public class SimpleVRKeypad : MonoBehaviour
{
    [Header("Target Input")]
    public TMP_InputField targetInput;

    [Header("Events")]
    public KeyPressedEvent OnKeyPressed;

    private void Reset()
    {
        if (OnKeyPressed == null) OnKeyPressed = new KeyPressedEvent();
    }

    public void PressKey(string key)
    {
        if (targetInput == null) return;

        if (key == "DEL")
        {
            if (targetInput.text.Length > 0)
                targetInput.text = targetInput.text.Substring(0, targetInput.text.Length - 1);
        }
        else if (key == "ENTER")
        {
            // doe submit actie - je kunt hier callbacks toevoegen
            targetInput.onSubmit.Invoke(targetInput.text);
        }
        else
        {
            targetInput.text += key;
        }

        OnKeyPressed?.Invoke(targetInput.text);
    }

    public void SetTarget(TMP_InputField input)
    {
        targetInput = input;
    }
}
