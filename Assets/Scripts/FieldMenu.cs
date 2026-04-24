using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FieldMenu : MonoBehaviour
{
    public GameObject optionsPanel, berryPanel, sprout1, sprout1Berry, sprout2, sprout2Berry, sprout3, sprout3Berry, sprout4, sprout4Berry, sprout5, sprout5Berry;
    public AudioSource buttonClick, water;
    public int fieldNumber, numOran, numLeppa, numLum, numWiki, numChilan, numEnigma;
    public TextMeshProUGUI field1Timer, field2Timer, field3Timer, field4Timer, field5Timer, oranTxt, leppaTxt, lumTxt, wikiTxt, chilanTxt, enigmaTxt;
    public Image field1, field2, field3, field4, field5, sprout1BerryImg, sprout2BerryImg, sprout3BerryImg, sprout4BerryImg, sprout5BerryImg;
    private int[] fieldControl = new int[7];
    private int[] fieldBerry = new int[7];
    private Boolean[] timerActive = new bool[7];
    private float[] fieldTime = new float[7];
    private float[] fieldMinutes = new float[7];
    private float[] fieldSeconds = new float[7];
    public Sprite oranSprite, leppaSprite, lumSprite, wikiSprite, chilanSprite, enigmaSprite;
    void Start()
    {
        initalizeElements();
    }

    private void initalizeElements()
    {
        optionsPanel.SetActive(false);
        sprout1.SetActive(false);
        sprout2.SetActive(false);
        sprout3.SetActive(false);
        sprout4.SetActive(false);
        sprout5.SetActive(false);
        field1Timer.text = "";
        field2Timer.text = "";
        field3Timer.text = "";
        field4Timer.text = "";
        field5Timer.text = "";
        field1.color = new Color32(248, 167, 36, 255);
        field2.color = new Color32(248, 167, 36, 255);
        field3.color = new Color32(248, 167, 36, 255);
        field4.color = new Color32(248, 167, 36, 255);
        field5.color = new Color32(248, 167, 36, 255);
        for (int i = 1; i <= 6; i++)
        {
            fieldControl[i] = 0;
            fieldBerry[i] = 0;
            timerActive[i] = false;
            fieldTime[i] = 0f;
        }
        //numOran = 1;
        //numLeppa = 0;
        //numLum = 0;
        //numWiki = 0;
        //numChilan = 0;
        //numEnigma = 0;
        oranTxt.text = "x" + PanelSelection.numOran;
        leppaTxt.text = "x" + PanelSelection.numLeppa;
        lumTxt.text = "x" + PanelSelection.numLum;
        wikiTxt.text = "x" + PanelSelection.numWiki;
        chilanTxt.text = "x" + PanelSelection.numChilan;
        enigmaTxt.text = "x" + PanelSelection.numEnigma;
    }
    public void fieldClicked()
    {
        if (fieldControl[fieldNumber] != 3)
        {
            buttonClick.Play();
            optionsPanel.SetActive(true);
            berryPanel.SetActive(false);
        }
        //Berry has been planted, watered, timer reaches 0 - collect berry and reset field
        if (fieldControl[fieldNumber] == 3 && !timerActive[fieldNumber])
        {
            decideYield();
            if (fieldNumber == 1)
            {
                sprout1.SetActive(false);
                field1.color = new Color32(248, 167, 36, 255);
            }
            if (fieldNumber == 2)
            {
                sprout2.SetActive(false);
                field2.color = new Color32(248, 167, 36, 255);
            }
            if (fieldNumber == 3)
            {
                sprout3.SetActive(false);
                field3.color = new Color32(248, 167, 36, 255);
            }
            if (fieldNumber == 4)
            {
                sprout4.SetActive(false);
                field4.color = new Color32(248, 167, 36, 255);
            }
            if (fieldNumber == 5)
            {
                sprout5.SetActive(false);
                field5.color = new Color32(248, 167, 36, 255);
            }
            fieldControl[fieldNumber] = 0;
            fieldBerry[fieldNumber] = 0;
        }
    }
    public void field1Clicked()
    {
        fieldNumber = 1;
        fieldClicked();
    }
    public void field2Clicked()
    {
        fieldNumber = 2;
        fieldClicked();
    }
    public void field3Clicked()
    {
        fieldNumber = 3;
        fieldClicked();
    }
    public void field4Clicked()
    {
        fieldNumber = 4;
        fieldClicked();
    }
    public void field5Clicked()
    {
        fieldNumber = 5;
        fieldClicked();
    }
    public void hoeClicked()
    {
        berryPanel.SetActive(false);
        //fieldControl[] = 0 -> default field
        //fieldControl[] = 1 -> field already tilled
        if (fieldControl[fieldNumber] == 0)
        {
            if (fieldNumber == 1)
            {
                field1.color = new Color32(148, 115, 63, 255);
            }
            if (fieldNumber == 2)
            {
                field2.color = new Color32(148, 115, 63, 255);
            }
            if (fieldNumber == 3)
            {
                field3.color = new Color32(148, 115, 63, 255);
            }
            if (fieldNumber == 4)
            {
                field4.color = new Color32(148, 115, 63, 255);
            }
            if (fieldNumber == 5)
            {
                field5.color = new Color32(148, 115, 63, 255);
            }
            fieldControl[fieldNumber] = 1;
        }
    }
    public void berryClicked()
    {
        berryPanel.SetActive(true);
    }
    public void wateringClicked()
    {
        berryPanel.SetActive(false);
        if (fieldControl[fieldNumber] == 2)
        {
            if (fieldNumber == 1)
            {
                field1.color = new Color32(96, 70, 28, 255);
            }
            if (fieldNumber == 2)
            {
                field2.color = new Color32(96, 70, 28, 255);
            }
            if (fieldNumber == 3)
            {
                field3.color = new Color32(96, 70, 28, 255);
            }
            if (fieldNumber == 4)
            {
                field4.color = new Color32(96, 70, 28, 255);
            }
            if (fieldNumber == 5)
            {
                field5.color = new Color32(96, 70, 28, 255);
            }
            water.Play();
            fieldControl[fieldNumber] = 3;
            optionsPanel.SetActive(false);
            setUpTimer();
        }
    }
    public void oranClicked()
    {
        //fieldControl[] = 2 -> berry planted
        //fieldBerry[] = 1 -> oran specifically planted
        if (fieldControl[fieldNumber] == 1 && PanelSelection.numOran > 0)
        {
            fieldControl[fieldNumber] = 2;
            fieldBerry[fieldNumber] = 1;
            PanelSelection.numOran--;
            oranTxt.text = "x" + PanelSelection.numOran;
            showSprout();
        }
        berryPanel.SetActive(false);
    }
    public void leppaClicked()
    {
        if (fieldControl[fieldNumber] == 1 && PanelSelection.numLeppa > 0)
        {
            fieldControl[fieldNumber] = 2;
            fieldBerry[fieldNumber] = 2;
            PanelSelection.numLeppa--;
            leppaTxt.text = "x" + PanelSelection.numLeppa;
            showSprout();
        }
        berryPanel.SetActive(false);
    }
    public void lumClicked()
    {
        if (fieldControl[fieldNumber] == 1 && PanelSelection.numLum > 0)
        {
            fieldControl[fieldNumber] = 2;
            fieldBerry[fieldNumber] = 3;
            PanelSelection.numLum--;
            lumTxt.text = "x" + PanelSelection.numLum;
            showSprout();
        }
        berryPanel.SetActive(false);
    }
    public void wikiClicked()
    {
        if (fieldControl[fieldNumber] == 1 && PanelSelection.numWiki > 0)
        {
            fieldControl[fieldNumber] = 2;
            fieldBerry[fieldNumber] = 4;
            PanelSelection.numWiki--;
            wikiTxt.text = "x" + PanelSelection.numWiki;
            showSprout();
        }
        berryPanel.SetActive(false);
    }
    public void chilanClicked()
    {
        if (fieldControl[fieldNumber] == 1 && PanelSelection.numChilan > 0)
        {
            fieldControl[fieldNumber] = 2;
            fieldBerry[fieldNumber] = 5;
            PanelSelection.numChilan--;
            chilanTxt.text = "x" + PanelSelection.numChilan;
            showSprout();
        }
        berryPanel.SetActive(false);
    }
    public void enigmaClicked()
    {
        if (fieldControl[fieldNumber] == 1 && PanelSelection.numEnigma > 0)
        {
            fieldControl[fieldNumber] = 2;
            fieldBerry[fieldNumber] = 6;
            PanelSelection.numEnigma--;
            enigmaTxt.text = "x" + PanelSelection.numEnigma;
            showSprout();
        }
        berryPanel.SetActive(false);
    }
    private void showSprout()
    {
        if (fieldNumber == 1)
        {
            sprout1.SetActive(true);
            sprout1Berry.SetActive(false);
        }
        if (fieldNumber == 2)
        {
            sprout2.SetActive(true);
            sprout2Berry.SetActive(false);
        }
        if (fieldNumber == 3)
        {
            sprout3.SetActive(true);
            sprout3Berry.SetActive(false);
        }
        if (fieldNumber == 4)
        {
            sprout4.SetActive(true);
            sprout4Berry.SetActive(false);
        }
        if (fieldNumber == 5)
        {
            sprout5.SetActive(true);
            sprout5Berry.SetActive(false);
        }

    }
    public void exitClicked()
    {
        buttonClick.Play();
        optionsPanel.SetActive(false);
        fieldNumber = 0;
    }
    private void setUpTimer()
    {
        timerActive[fieldNumber] = true;
        if (fieldBerry[fieldNumber] == 1)
        {
            fieldTime[fieldNumber] = 20f;
            //fieldTime[fieldNumber] = 2f;
        }
        if (fieldBerry[fieldNumber] == 2)
        {
            fieldTime[fieldNumber] = 40f;
            //fieldTime[fieldNumber] = 2f;
        }
        if (fieldBerry[fieldNumber] == 3)
        {
            fieldTime[fieldNumber] = 60f;
            //fieldTime[fieldNumber] = 3f;
        }
        if (fieldBerry[fieldNumber] == 4)
        {
            fieldTime[fieldNumber] = 80f;
            //fieldTime[fieldNumber] = 4f;
        }
        if (fieldBerry[fieldNumber] == 5)
        {
            fieldTime[fieldNumber] = 100f;
            //fieldTime[fieldNumber] = 5f;
        }
        if (fieldBerry[fieldNumber] == 6)
        {
            fieldTime[fieldNumber] = 120f;
            //fieldTime[fieldNumber] = 6f;
        }
    }
    void Update()
    {
        timerControl();
    }
    private void timerControl()
    {
        for (int i = 1; i <= 6; i++)
        {
            if (timerActive[i] == true)
            {
                if (fieldTime[i] > 0 && fieldBerry[i] != 0)
                {
                    fieldTime[i] -= Time.deltaTime;
                    displayTime(fieldTime[i], i);
                } else
                {
                    if (i == 1)
                    {
                        field1Timer.text = "";
                        fieldTime[i] = -1f;
                        timerActive[i] = false;
                        if (fieldBerry[i] == 1)
                        {
                            sprout1BerryImg.sprite = oranSprite;
                        }
                        if (fieldBerry[i] == 2)
                        {
                            sprout1BerryImg.sprite = leppaSprite;
                        }
                        if (fieldBerry[i] == 3)
                        {
                            sprout1BerryImg.sprite = lumSprite;
                        }
                        if (fieldBerry[i] == 4)
                        {
                            sprout1BerryImg.sprite = wikiSprite;
                        }
                        if (fieldBerry[i] == 5)
                        {
                            sprout1BerryImg.sprite = chilanSprite;
                        }
                        if (fieldBerry[i] == 6)
                        {
                            sprout1BerryImg.sprite = enigmaSprite;
                        }
                        sprout1Berry.SetActive(true);
                    }
                    if (i == 2)
                    {
                        field2Timer.text = "";
                        fieldTime[i] = -1f;
                        timerActive[i] = false;
                        if (fieldBerry[i] == 1)
                        {
                            sprout2BerryImg.sprite = oranSprite;
                        }
                        if (fieldBerry[i] == 2)
                        {
                            sprout2BerryImg.sprite = leppaSprite;
                        }
                        if (fieldBerry[i] == 3)
                        {
                            sprout2BerryImg.sprite = lumSprite;
                        }
                        if (fieldBerry[i] == 4)
                        {
                            sprout2BerryImg.sprite = wikiSprite;
                        }
                        if (fieldBerry[i] == 5)
                        {
                            sprout2BerryImg.sprite = chilanSprite;
                        }
                        if (fieldBerry[i] == 6)
                        {
                            sprout2BerryImg.sprite = enigmaSprite;
                        }
                        sprout2Berry.SetActive(true);
                    }
                    if (i == 3)
                    {
                        field3Timer.text = "";
                        fieldTime[i] = -1f;
                        timerActive[i] = false;
                        if (fieldBerry[i] == 1)
                        {
                            sprout3BerryImg.sprite = oranSprite;
                        }
                        if (fieldBerry[i] == 2)
                        {
                            sprout3BerryImg.sprite = leppaSprite;
                        }
                        if (fieldBerry[i] == 3)
                        {
                            sprout3BerryImg.sprite = lumSprite;
                        }
                        if (fieldBerry[i] == 4)
                        {
                            sprout3BerryImg.sprite = wikiSprite;
                        }
                        if (fieldBerry[i] == 5)
                        {
                            sprout3BerryImg.sprite = chilanSprite;
                        }
                        if (fieldBerry[i] == 6)
                        {
                            sprout3BerryImg.sprite = enigmaSprite;
                        }
                        sprout3Berry.SetActive(true);
                    }
                    if (i == 4)
                    {
                        field4Timer.text = "";
                        fieldTime[i] = -1f;
                        timerActive[i] = false;
                        if (fieldBerry[i] == 1)
                        {
                            sprout4BerryImg.sprite = oranSprite;
                        }
                        if (fieldBerry[i] == 2)
                        {
                            sprout4BerryImg.sprite = leppaSprite;
                        }
                        if (fieldBerry[i] == 3)
                        {
                            sprout4BerryImg.sprite = lumSprite;
                        }
                        if (fieldBerry[i] == 4)
                        {
                            sprout4BerryImg.sprite = wikiSprite;
                        }
                        if (fieldBerry[i] == 5)
                        {
                            sprout4BerryImg.sprite = chilanSprite;
                        }
                        if (fieldBerry[i] == 6)
                        {
                            sprout4BerryImg.sprite = enigmaSprite;
                        }
                        sprout4Berry.SetActive(true);
                    }
                    if (i == 5)
                    {
                        field5Timer.text = "";
                        fieldTime[i] = -1f;
                        timerActive[i] = false;
                        if (fieldBerry[i] == 1)
                        {
                            sprout5BerryImg.sprite = oranSprite;
                        }
                        if (fieldBerry[i] == 2)
                        {
                            sprout5BerryImg.sprite = leppaSprite;
                        }
                        if (fieldBerry[i] == 3)
                        {
                            sprout5BerryImg.sprite = lumSprite;
                        }
                        if (fieldBerry[i] == 4)
                        {
                            sprout5BerryImg.sprite = wikiSprite;
                        }
                        if (fieldBerry[i] == 5)
                        {
                            sprout5BerryImg.sprite = chilanSprite;
                        }
                        if (fieldBerry[i] == 6)
                        {
                            sprout5BerryImg.sprite = enigmaSprite;
                        }
                        sprout5Berry.SetActive(true);
                    }
                }
            }
        }
    }
    private void displayTime(float time, int field)
    {
        fieldMinutes[field] = Mathf.FloorToInt(time / 60);
        fieldSeconds[field] = Mathf.FloorToInt(time % 60);

        if (field == 1)
        {
            field1Timer.text = string.Format("{0:00}:{1:00}", fieldMinutes[field], fieldSeconds[field]);
        }
        if (field == 2)
        {
            field2Timer.text = string.Format("{0:00}:{1:00}", fieldMinutes[field], fieldSeconds[field]);
        }
        if (field == 3)
        {
            field3Timer.text = string.Format("{0:00}:{1:00}", fieldMinutes[field], fieldSeconds[field]);
        }
        if (field == 4)
        {
            field4Timer.text = string.Format("{0:00}:{1:00}", fieldMinutes[field], fieldSeconds[field]);
        }
        if (field == 5)
        {
            field5Timer.text = string.Format("{0:00}:{1:00}", fieldMinutes[field], fieldSeconds[field]);
        }
    }
    private void decideYield()
    {
        //There is a 50% chance for a tree to yield two berries of the same planted type
        //50% chance to yield one berry for same rarity and one of next highest rarity
        int chance = UnityEngine.Random.Range(0, 2);
        if (chance == 0)
        {
            if (fieldBerry[fieldNumber] == 1)
            {
                print("Two oran");
                PanelSelection.numOran += 2;
            }
            if (fieldBerry[fieldNumber] == 2)
            {
                print("Two leppa");
                PanelSelection.numLeppa += 2;
            }
            if (fieldBerry[fieldNumber] == 3)
            {
                print("Two lum");
                PanelSelection.numLum += 2;
            }
            if (fieldBerry[fieldNumber] == 4)
            {
                print("Two wiki");
                PanelSelection.numWiki += 2;
            }
            if (fieldBerry[fieldNumber] == 5)
            {
                print("Two chilan");
                PanelSelection.numChilan += 2;
            }
            if (fieldBerry[fieldNumber] == 6)
            {
                print("One enigma");
                PanelSelection.numEnigma++;
            }
        } else if (chance == 1)
        {
            if (fieldBerry[fieldNumber] == 1)
            {
                print("One oran, one leppa");
                PanelSelection.numOran++;
                PanelSelection.numLeppa++;
            }
            if (fieldBerry[fieldNumber] == 2)
            {
                print("One leppa, one lum");
                PanelSelection.numLeppa++;
                PanelSelection.numLum++;
            }
            if (fieldBerry[fieldNumber] == 3)
            {
                print("One lum, one wiki");
                PanelSelection.numLum++;
                PanelSelection.numWiki++;
            }
            if (fieldBerry[fieldNumber] == 4)
            {
                print("One wiki, one chilan");
                PanelSelection.numWiki++;
                PanelSelection.numChilan++;
            }
            if (fieldBerry[fieldNumber] == 5)
            {
                print("One chilan, one enigma");
                PanelSelection.numChilan++;
                PanelSelection.numEnigma++;
            }
            if (fieldBerry[fieldNumber] == 6)
            {
                print("Two enigma");
                PanelSelection.numEnigma += 2;
            }
        }
        oranTxt.text = "x" + PanelSelection.numOran;
        leppaTxt.text = "x" + PanelSelection.numLeppa;
        lumTxt.text = "x" + PanelSelection.numLum;
        wikiTxt.text = "x" + PanelSelection.numWiki;
        chilanTxt.text = "x" + PanelSelection.numChilan;
        enigmaTxt.text = "x" + PanelSelection.numEnigma;
    }
    public void arrowClicked()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
