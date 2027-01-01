using UnityEngine;
using TMPro;
using System.Collections;

public class SimpleForkliftTraining : MonoBehaviour
{
    public TextMeshProUGUI instructionText;

    private int stepIndex = 0;
    private string[] steps = new string[]
        {
        "Step 1: Press the  RED ignition button to start the forklift.",
        "Step 2: Grab the steering wheel and turn it.",
        "Step 3: To the left of the steering wheel, there's a cube for movement.",
        "Step 4: Green cube is for moving forward.",
        "Step 5: Red cube is for moving backward.",
        "Step 6: On the right side, there are cubes for lifting the fork.",
        "Step 7: Green cube is for lifting UP.",
        "Step 8: Red cube is for moving the fork DOWN.",
        "Hurray! You learned the controls. Now lift the object in front of you!"
        };
    void Start()
    {
        ShowCurrentStep();
    }

    public void NextStep()
    {
        stepIndex++;
        if (stepIndex < steps.Length)
        {
            ShowCurrentStep();
        }
        else
        {
            StartCoroutine(HideTextAfterDelay());
        }
    }

    private void ShowCurrentStep()
    {
        instructionText.text = steps[stepIndex];
    }

    private IEnumerator HideTextAfterDelay()
    {
        yield return new WaitForSeconds(1f);
        instructionText.text = "";
    }


}
