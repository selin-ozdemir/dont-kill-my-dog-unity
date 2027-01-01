using UnityEngine;
using UnityEngine.UI;

public class StatBars : MonoBehaviour
{
    public Dog dog;
    public Slider energyBar;
    public Slider fullnessBar;
    public Slider hygieneBar;

    void Update()
    {
        energyBar.value = dog.energy;
        fullnessBar.value = dog.fullness;
        hygieneBar.value = dog.hygiene;
    }
}