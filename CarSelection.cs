using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CarSelection : MonoBehaviour
{
    [Header("Buttons and Canvas")]
    public Button nextButton;
    public Button previousButton;

    private int currentCar;
    private GameObject[] CarList;

    private void Awake()
    {
        chooseCar(0);
    }

    private void start()
    {
        currentCar = PlayerPrefs.GetInt("CarSelected");
        // feeding car models to CarList array
        CarList = new GameObject[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
            CarList[i] = transform.GetChild(i).gameObject;

            // keeping track of currentcar

        foreach (GameObject go in CarList)
            go.SetActive(false);

        if (CarList[currentCar])
            CarList[currentCar].SetActive(true);
    }


    private void chooseCar(int index)
    {
        previousButton.interactable = (currentCar != 0);
        nextButton.interactable = (currentCar != transform.childCount - 1);
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(i == index);
        }
    }
    public void switchCar(int switchCars)
    {
        currentCar += switchCars;
        chooseCar(currentCar);
    }
    public void playGame()
    {
       PlayerPrefs.SetInt("CarSelected", currentCar);
        SceneManager.LoadScene("scene_day");
    }
}

