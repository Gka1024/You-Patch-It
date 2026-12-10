using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WarningPopup : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text warningTitle;
    [SerializeField] private TMP_Text warningDesc;
    [SerializeField] private Button confirmButton;

    private void Awake()
    {
        confirmButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        confirmButton.onClick.RemoveListener(Close);
    }

    public void OpenWarning(string title, string desc)
    {
        warningTitle.SetText(title);
        warningDesc.SetText(desc);

        gameObject.SetActive(true);
    }

    public void OpenEncounter(Encounter encounter)
    {
        if (encounter == null)
            return;

        warningTitle.SetText(encounter.Name);
        warningDesc.SetText(GetEncounterDescription(encounter));

        gameObject.SetActive(true);
    }

    private string GetEncounterDescription(Encounter encounter)
    {
        StringBuilder builder = new StringBuilder();

        builder.AppendLine(encounter.Description);

        if (encounter.EncounterResources == null || encounter.EncounterResources.Count == 0)
            return builder.ToString();

        builder.AppendLine();
        builder.AppendLine("[변동 사항]");

        foreach (EncounterResource resource in encounter.EncounterResources)
        {
            builder.AppendLine(GetEncounterText(resource));
        }

        return builder.ToString();
    }

    private string GetEncounterText(EncounterResource resource)
    {
        string goodsName = resource.goodsType switch
        {
            GoodsType.Trust => "신뢰도",
            GoodsType.DevelopResource => "리소스",
            GoodsType.Player => "플레이어 수",
            GoodsType.Money => "운영자금",
            _ => "알 수 없음"
        };

        string value = $"{(resource.isNegative ? "-" : "")}{resource.value}";

        if (resource.valueFormat == ValueFormat.Percent)
            value += "%";

        string period = resource.valuePeriod switch
        {
            ValuePeriod.CurrentSeason => " (이번 시즌)",
            ValuePeriod.Total => " (전체)",
            _ => ""
        };

        return $"{goodsName} : {value}{period}";
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}