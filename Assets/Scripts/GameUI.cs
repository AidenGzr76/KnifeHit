using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField]
    private GameObject restartButton;

    [Header("Knife Count Display")]
    [SerializeField]
    private GameObject panelKnifes;
    [SerializeField]
    private GameObject iconknife;
    [SerializeField]
    private Color usedKnifeIconColor;

    public void ShowRestartButton()
    {
        restartButton.SetActive(true);
    }

    public void SetInitialDisplayedKnifeCount(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Instantiate(iconknife, panelKnifes.transform);
        }
    }

    private int knifeIconIndexToChange = 0;
    public void DecrementDisplayedKnifeCount()
{
    // این شرط امنیتی را اضافه کن:
    // اگر ایندکس فعلی از تعداد کل بچه‌های پنل بیشتر یا مساوی بود، یعنی تموم شده، پس خارج شو.
    if (knifeIconIndexToChange >= panelKnifes.transform.childCount)
    {
        return; 
    }

    panelKnifes.transform.GetChild(knifeIconIndexToChange++)
        .GetComponent<Image>().color = usedKnifeIconColor;
}
}
