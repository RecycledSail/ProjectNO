using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class RegimentUI : MonoBehaviour
{
    //눈에 직접 보이는 이미지/텍스트
    public TMP_Text unitPop;
    public Image statusImage;

    private Regiment regiment;
    private UnityEvent dayUIEvent;

    public void SetRegiment(Regiment regiment)
    {
        this.regiment = regiment;
        UpdateRegimentUI();
    }

    private void Start()
    {
        if (regiment == null || GameManager.Instance == null)
            return;

        dayUIEvent = GameManager.Instance.dayUIEvent;
        dayUIEvent.AddListener(CheckUpdateRegimentUI);
    }

    private void OnDestroy()
    {
        dayUIEvent?.RemoveListener(CheckUpdateRegimentUI);
    }

    private void CheckUpdateRegimentUI()
    {
        if (CheckAliveRegiment())
            UpdateRegimentUI();
        else
            Destroy(gameObject);
    }

    private bool CheckAliveRegiment()
    {
        return regiment != null && regiment.GetUnitCount() > 0;
    }

    private void UpdateRegimentUI()
    {
        if (regiment == null || unitPop == null)
        {
            return;
        }

        unitPop.text = regiment.GetUnitCount().ToString();
    }
}
