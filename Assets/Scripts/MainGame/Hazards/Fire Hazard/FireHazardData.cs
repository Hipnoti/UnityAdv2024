using UnityEngine;

[CreateAssetMenu(fileName = "Fire Hazard Data", menuName = "Hazards/Fire Hazard", order = 0)]
public class FireHazardData : ScriptableObject
{
    public int MinimumDamage => minimumDamage;
    public int MaximumDamage => maximumDamage;
    
    [SerializeField] private int minimumDamage = 5;
    [SerializeField] private int maximumDamage = 10;
}