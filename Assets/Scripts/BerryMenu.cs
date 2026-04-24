using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using UnityEngine.SceneManagement;

public class BerryMenu : MonoBehaviour
{
    public GameObject berryPanel, commonPokemonPrefab, pokemonPanel, timerPanel, oranPanel, leppaPanel, lumPanel, wikiPanel, chilanPanel, enigmaPanel, forestImage, type2Button;
    public Button basket, oranBerry, exit, admin;
    public AudioSource clickEffect, pokemonAppeared, forestMusic;
    public TextMeshProUGUI oranTxt, leppaTxt, lumTxt, wikiTxt, chilanTxt, enigmaTxt, timer, pokemonName, dex, type1, type2, rarity, height, weight;
    public Canvas canvas;
    public MovePokemon mp;
    public Image pokemonImage;
    private int numOran, numLeppa, numLum, numWiki, numChilan, numEnigma, pokemonRarity, tempRarity, numComPokemon, numUncomPokemon, numRarePokemon, numURarePokemon, numMythicalPokemon, numLegendPokemon;
    private float time;
    private Boolean timerActive, okClicked;
    private RectTransform pokemonLocation;
    private GameObject commonPokemon;
    public CommonPokemon prefabTest;
    private CommonPokemon newTest;
    public UncommonPokemon uncomPrefab;
    private UncommonPokemon newUncommon;
    public RarePokemon rarePrefab;
    private RarePokemon newRare;
    public UltraRarePokemon uRarePrefab;
    private UltraRarePokemon newURare;
    public MythicalPokemon mythicalPrefab;
    private MythicalPokemon newMythical;
    public LegendaryPokemon legendaryPrefab;
    private LegendaryPokemon newLegendary;
    private Vector2 temporaryPosition;
    void Start()
    {
        initalizeElements();
    }

    private void initalizeElements()
    {
        //numOran = 5;
        //numLeppa = 5;
        //numLum = 5;
        //numWiki = 5;
        //numChilan = 5;
        //numEnigma = 5;
        pokemonRarity = 0;
        oranTxt.text = "x" + PanelSelection.numOran;
        leppaTxt.text = "x" + PanelSelection.numLeppa;
        lumTxt.text = "x" + PanelSelection.numLum;
        wikiTxt.text = "x" + PanelSelection.numWiki;
        chilanTxt.text = "x" + PanelSelection.numChilan;
        enigmaTxt.text = "x" + PanelSelection.numEnigma;
        berryPanel.SetActive(false);
        timer.text = "";
        timerActive = false;
        okClicked = false;
        pokemonPanel.SetActive(false);
        timerPanel.SetActive(false);
        admin.enabled = false;
        numComPokemon = 0;
        numUncomPokemon = 0;
        numRarePokemon = 0;
        numURarePokemon = 0;
        numMythicalPokemon = 0;
        numLegendPokemon = 0;
        tempRarity = 0;
    }

    public void basketClicked()
    {
        //Only open berry panel if there isn't already an active timer
        if (timerActive == false)
        {
            basketMenu();
        }
        if (tempRarity == 1)
        {
            pokemonLocation = newTest.pokemonLocation;
            temporaryPosition = pokemonLocation.position;
            StartCoroutine(delayToggle(1));
        }
        if (tempRarity == 2)
        {
            pokemonLocation = newUncommon.pokemonLocation;
            temporaryPosition = pokemonLocation.position;
            StartCoroutine(delayToggle(2));
        }
        if (tempRarity == 3)
        {
            pokemonLocation = newRare.pokemonLocation;
            temporaryPosition = pokemonLocation.position;
            StartCoroutine(delayToggle(3));
        }
        if (tempRarity == 4)
        {
            pokemonLocation = newURare.pokemonLocation;
            temporaryPosition = pokemonLocation.position;
            StartCoroutine(delayToggle(4));
        }
        if (tempRarity == 5)
        {
            pokemonLocation = newMythical.pokemonLocation;
            temporaryPosition = pokemonLocation.position;
            StartCoroutine(delayToggle(5));
        }
        if (tempRarity == 6)
        {
            pokemonLocation = newLegendary.pokemonLocation;
            temporaryPosition = pokemonLocation.position;
            StartCoroutine(delayToggle(6));
        }
    }

    private void basketMenu()
    {
        berryPanel.SetActive(true);
        oranPanel.SetActive(false);
        leppaPanel.SetActive(false);
        lumPanel.SetActive(false);
        wikiPanel.SetActive(false);
        chilanPanel.SetActive(false);
        enigmaPanel.SetActive(false);
        clickEffect.Play();
    }

    public void oranClicked()
    {
        if (PanelSelection.numOran > 0)
        {
            berryPanel.SetActive(false);
            clickEffect.Play();
            PanelSelection.numOran--;
            oranTxt.text = "x" + PanelSelection.numOran;
            setTimer(1);
        }
    }

    public void leppaClicked()
    {
        if (PanelSelection.numLeppa > 0)
        {
            berryPanel.SetActive(false);
            clickEffect.Play();
            PanelSelection.numLeppa--;
            leppaTxt.text = "x" + PanelSelection.numLeppa;
            setTimer(2);
        }
    }

    public void lumClicked()
    {
        if (PanelSelection.numLum > 0)
        {
            berryPanel.SetActive(false);
            clickEffect.Play();
            PanelSelection.numLum--;
            lumTxt.text = "x" + PanelSelection.numLum;
            setTimer(3);
        }
    }

    public void wikiClicked()
    {
        if (PanelSelection.numWiki > 0)
        {
            berryPanel.SetActive(false);
            clickEffect.Play();
            PanelSelection.numWiki--;
            wikiTxt.text = "x" + PanelSelection.numWiki;
            setTimer(4);
        }
    }

    public void chilanClicked()
    {
        if (PanelSelection.numChilan > 0)
        {
            berryPanel.SetActive(false);
            clickEffect.Play();
            PanelSelection.numChilan--;
            chilanTxt.text = "x" + PanelSelection.numChilan;
            setTimer(5);
        }
    }
    
    public void enigmaClicked()
    {
        if (PanelSelection.numEnigma > 0)
        {
            berryPanel.SetActive(false);
            clickEffect.Play();
            PanelSelection.numEnigma--;
            enigmaTxt.text = "x" + PanelSelection.numEnigma;
            setTimer(6);
        }
    }

    public void adminClicked()
    {
        time = 0f;
    }
    private void setTimer(int berryType)
    {
        if (berryType == 1)
        {
            time = 10f;
            pokemonRarity = 1;
        }
        if (berryType == 2)
        {
            time = 20f;
            pokemonRarity = 2;
        }
        if (berryType == 3)
        {
            time = 30f;
            pokemonRarity = 3;
        }
        if (berryType == 4)
        {
            time = 40f;
            pokemonRarity = 4;
        }
        if (berryType == 5)
        {
            time = 50f;
            pokemonRarity = 5;
        }
        if (berryType == 6)
        {
            time = 60f;
            pokemonRarity = 6;
        }
        timerActive = true;
        admin.enabled = true;
    }

    public void exitClicked()
    {
        berryPanel.SetActive(false);
        clickEffect.Play();
    }

    void Update()
    {
        timerControl();
    }

    private void timerControl()
    {
        if (timerActive)
        {
            if (time > 0 && pokemonRarity != 0)
            {
                timerPanel.SetActive(true);
                time -= Time.deltaTime;
                displayTime(time);
            }
            else
            {
                timerPanel.SetActive(false);
                timer.text = "";
                time = -1f;
                timerActive = false;
                admin.enabled = false;
                pokemonPanelControl();
            }
        }
    }

    public void displayTime(float time)
    {
        float minutes = Mathf.FloorToInt(time / 60);
        float seconds = Mathf.FloorToInt(time % 60);

        timer.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void pokemonPanelControl()
    {
        tempRarity = pokemonRarity;
        generatePokemon();
        pokemonPanel.SetActive(true);
        StartCoroutine(pokemonAppearedAudio());
        StartCoroutine (waitUntilOK(tempRarity));
    }

    IEnumerator waitUntilOK(int tempRarity)
    {
        okClicked = false;
        while (!okClicked)
        {
            yield return null;
        }
        pokemonPanel.SetActive(false);
        if (tempRarity == 1)
        {
            newTest.enableFollow();
        }
        if (tempRarity == 2)
        {
            newUncommon.enableFollow();
        }
        if (tempRarity == 3)
        {
            newRare.enableFollow();
        }
        if (tempRarity == 4)
        {
            newURare.enableFollow();
        }
        if (tempRarity == 5)
        {
            newMythical.enableFollow();
        }
        if (tempRarity == 6)
        {
            newLegendary.enableFollow();
        }
        //generatePokemon();
    }

    public void generatePokemon()
    {
        //Rarity of 1 = common
        if (pokemonRarity == 1)
        {
            newTest = Instantiate(prefabTest, forestImage.transform);
            newTest.DecideSpecies();
            numComPokemon++;
            updateUI(1);
        }
        //Rarity of 2 = uncommon
        if (pokemonRarity == 2)
        {
            newUncommon = Instantiate(uncomPrefab, forestImage.transform);
            newUncommon.DecideSpecies();
            numUncomPokemon++;
            updateUI(2);
        }
        //Rarity of 3 = rare
        if (pokemonRarity == 3)
        {
            newRare = Instantiate(rarePrefab, forestImage.transform);
            newRare.DecideSpecies();
            numRarePokemon++;
            updateUI(3);
        }
        //Rarity of 4 = ultra rare
        if (pokemonRarity == 4)
        {
            newURare = Instantiate(uRarePrefab, forestImage.transform);
            newURare.DecideSpecies();
            numURarePokemon++;
            updateUI(4);
        }
        if (pokemonRarity == 5)
        {
            newMythical = Instantiate(mythicalPrefab, forestImage.transform);
            newMythical.DecideSpecies();
            numMythicalPokemon++;
            updateUI(5);
        }
        if (pokemonRarity == 6)
        {
            newLegendary = Instantiate(legendaryPrefab, forestImage.transform);
            newLegendary.DecideSpecies();
            numLegendPokemon++;
            updateUI(6);
        }
        pokemonRarity = 0;
    }
    public void okButtonClicked()
    {
        okClicked = true;
        clickEffect.Play();
    }

    IEnumerator pokemonAppearedAudio()
    {
        forestMusic.Pause();
        pokemonAppeared.Play();
        while(pokemonAppeared.isPlaying)
        {
            yield return null;
        }
        forestMusic.UnPause();
    }

    private void updateUI(int pokemonRarity)
    {
        if (pokemonRarity == 1)
        {
            pokemonName.text = newTest.species;
            pokemonImage.sprite = newTest.pokemonImage.sprite;
            type1.text = newTest.type1;
            if (newTest.type2 != null)
            {
                type2.text = newTest.type2;
            }
            else
            {
                type2.text = "";
            }
            dex.text = "# " + newTest.dexNumber;
            rarity.text = "Rarity: " + newTest.rarity;
            height.text = "Height: " + newTest.height;
            weight.text = "Weight: " + newTest.weight.ToString() + "lbs";
        }
        if (pokemonRarity == 2)
        {
            pokemonName.text = newUncommon.species;
            pokemonImage.sprite = newUncommon.pokemonImage.sprite;
            type1.text = newUncommon.type1;
            if (newUncommon.type2 != null)
            {
                type2.text = newUncommon.type2;
            }
            else
            {
                type2.text = "";
            }
            dex.text = "# " + newUncommon.dexNumber;
            rarity.text = "Rarity: " + newUncommon.rarity;
            height.text = "Height: " + newUncommon.height;
            weight.text = "Weight: " + newUncommon.weight.ToString() + "lbs";
        }
        if (pokemonRarity == 3)
        {
            pokemonName.text = newRare.species;
            pokemonImage.sprite = newRare.pokemonImage.sprite;
            type1.text = newRare.type1;
            if (newRare.type2 != null)
            {
                type2.text = newRare.type2;
            }
            else
            {
                type2.text = "";
            }
            dex.text = "# " + newRare.dexNumber;
            rarity.text = "Rarity: " + newRare.rarity;
            height.text = "Height: " + newRare.height;
            weight.text = "Weight: " + newRare.weight.ToString() + "lbs";
        }
        if (pokemonRarity == 4)
        {
            pokemonName.text = newURare.species;
            pokemonImage.sprite = newURare.pokemonImage.sprite;
            type1.text = newURare.type1;
            if (newURare.type2 != null)
            {
                type2.text = newURare.type2;
            }
            else
            {
                type2.text = "";
            }
            dex.text = "# " + newURare.dexNumber;
            rarity.text = "Rarity: " + newURare.rarity;
            height.text = "Height: " + newURare.height;
            weight.text = "Weight: " + newURare.weight.ToString() + "lbs";
        }
        if (pokemonRarity == 5)
        {
            pokemonName.text = newMythical.species;
            pokemonImage.sprite = newMythical.pokemonImage.sprite;
            type1.text = newMythical.type1;
            if (newMythical.type2 != null)
            {
                type2.text = newMythical.type2;
            }
            else
            {
                type2.text = "";
            }
            dex.text = "# " + newMythical.dexNumber;
            rarity.text = "Rarity: " + newMythical.rarity;
            height.text = "Height: " + newMythical.height;
            weight.text = "Weight: " + newMythical.weight.ToString() + "lbs";
        }
        if (pokemonRarity == 6)
        {
            pokemonName.text = newLegendary.species;
            pokemonImage.sprite = newLegendary.pokemonImage.sprite;
            type1.text = newLegendary.type1;
            if (newLegendary.type2 != null)
            {
                type2.text = newLegendary.type2;
            }
            else
            {
                type2.text = "";
            }
            dex.text = "# " + newLegendary.dexNumber;
            rarity.text = "Rarity: " + newLegendary.rarity;
            height.text = "Height: " + newLegendary.height;
            weight.text = "Weight: " + newLegendary.weight.ToString() + "lbs";
        }
    }

    IEnumerator delayToggle(int pokemonRarity)
    {
        if (pokemonRarity == 1)
        {
            while (newTest.currentlyMoving)
            {
                yield return null;
            }
            newTest.disableFollow();
            newTest.pokemonLocation.position = temporaryPosition;
        }
        if (pokemonRarity == 2)
        {
            while(newUncommon.currentlyMoving)
            {
                yield return null;
            }
            newUncommon.disableFollow();
            newUncommon.pokemonLocation.position = temporaryPosition;
        }
        if (pokemonRarity == 3)
        {
            while (newRare.currentlyMoving)
            {
                yield return null;
            }
            newRare.disableFollow();
            newRare.pokemonLocation.position = temporaryPosition;
        }
        if (pokemonRarity == 4)
        {
            while (newURare.currentlyMoving)
            {
                yield return null;
            }
            newURare.disableFollow();
            newURare.pokemonLocation.position = temporaryPosition;
        }
        if (pokemonRarity == 5)
        {
            while (newMythical.currentlyMoving)
            {
                yield return null;
            }
            newMythical.disableFollow();
            newMythical.pokemonLocation.position = temporaryPosition;
        }
        if (pokemonRarity == 6)
        {
            while (newLegendary.currentlyMoving)
            {
                yield return null;
            }
            newLegendary.disableFollow();
            newLegendary.pokemonLocation.position = temporaryPosition;
        }
    }
    public void arrowClicked()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
