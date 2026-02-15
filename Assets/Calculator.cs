using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Text;
using System.IO;
using System;

public class Calculator : MonoBehaviour
{
    public int StartValue = 0;
    public int Target = 0;
    public int NumberOfSteps = 0;

    public InputField StartValueInputField;
    public InputField TargetValueInputField;
    public InputField BreakdownOfCalculationInputField;

    public Text NumberOfStepsText;
    public Button CalculateNumberOfSteps;

    public GameObject PanelOfDownload;
    public Text PanelText;

    public GameObject PanelOfCloseSoftware;

    public void Start()
    {
        StartValueInputField.text = StartValue.ToString();
        TargetValueInputField.text = Target.ToString();
    }
    public void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PanelOfCloseSoftware.SetActive(true);
        }
    }

    public void LoadStartValue(string startValue)
    {
        int.TryParse(StartValueInputField.text, out StartValue);
        print(StartValue);
    }
    public void LoadTargetValue(string targetValue)
    {
        int.TryParse(TargetValueInputField.text, out Target);
    }
    public void Count()
    {
        List<string> Operations = BuildOperations(StartValue, Target); //liste avec opérations optimales
        NumberOfSteps = Operations.Count;
        string BreakdownOfCalculation = SimulateAndBuildTrace(StartValue, Operations);
        Debug.Log("Number of steps = " + NumberOfSteps);
        NumberOfStepsText.text = "Number of steps : " + NumberOfSteps;
        Debug.Log(BreakdownOfCalculation);
        BreakdownOfCalculationInputField.text = BreakdownOfCalculation;
    }
    public void CopyToClipboard()
    {
        GUIUtility.systemCopyBuffer = BreakdownOfCalculationInputField.text;
    }
    public List<string> BuildOperations(int startValue, int Target)// on construit de Target vers StartValue
    {
        List<string> StepsInReverseOrder = new List<string>();
        int CurrentTarget = Target;

        while (CurrentTarget > startValue)
        {
            if (CurrentTarget % 2 == 1)
            {
                CurrentTarget += 1;
                StepsInReverseOrder.Add("-1");
            }
            else
            {
                CurrentTarget /= 2;
                StepsInReverseOrder.Add("×2");
            }
        }
        int DecrementsNeeded = StartValue - CurrentTarget;
        for (int i = 0; i < DecrementsNeeded; i++)
        {
            StepsInReverseOrder.Add("-1");
        }

        StepsInReverseOrder.Reverse();//on remet la liste dans le bon sens

        return StepsInReverseOrder;
    }
    public string SimulateAndBuildTrace(int StartValue, List<string> operations)//met les opérations dans l'ordre
    {
        StringBuilder SB = new StringBuilder();
        int Value = StartValue;

        SB.AppendLine("Breakdown of Calculation :");
        SB.AppendLine("Start = " + Value);

        for (int i = 0; i < operations.Count; i++)
        {
            string Operation = operations[i];

            if (Operation == "×2")
            {
                Value *= 2;
            }
            else if (Operation == "-1")
            {
                Value -= 1;
            }

            SB.AppendLine((i + 1) + ") " + Operation + " => " + Value);
        }
        return SB.ToString();
    }

    public void ExportCSVToDownloads()
    {
        List<string> operations = BuildOperations(StartValue, Target);

        StringBuilder csv = new StringBuilder();
        csv.AppendLine("Step;Operation;Before;After");

        int value = StartValue;

        for (int i = 0; i < operations.Count; i++)
        {
            int before = value;
            string op = operations[i];

            if (op == "×2") value *= 2;
            else if (op == "-1") value -= 1;

            csv.Append(i + 1).Append(';')
               .Append(op).Append(';')
               .Append(before).Append(';')
               .Append(value).AppendLine();
        }

        string downloadsPath = GetDownloadsPath();
        Directory.CreateDirectory(downloadsPath);

        string fileName = $"Broken_Calculator_{StartValue}_to_{Target}_{DateTime.Now:dd-MM-yyyy}.csv";
        string fullPath = Path.Combine(downloadsPath, fileName);

        File.WriteAllText(fullPath, csv.ToString(), Encoding.UTF8);
        Debug.Log("CSV downloaded at : " + fullPath);
        PanelOfDownload.SetActive(true);
        PanelText.text = "CSV downloaded at : " + fullPath;
    }
    public void ClosePanelOfDownload()
    {
        PanelOfDownload.SetActive(false);
    }
    public void CloseSoftware()
    {
        Application.Quit();
    }
    public void DontCloseSoftware()
    {
        PanelOfCloseSoftware.SetActive(false);
    }
    private string GetDownloadsPath()
    {
        string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (string.IsNullOrWhiteSpace(home))
            home = Environment.GetFolderPath(Environment.SpecialFolder.Personal);

        return Path.Combine(home, "Downloads");
    }
}