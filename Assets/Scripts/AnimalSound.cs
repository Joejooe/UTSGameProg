using UnityEngine;

public class AnimalSound : MonoBehaviour
{
    [SerializeField] private string sound = "";
    public string Sound => sound;
}