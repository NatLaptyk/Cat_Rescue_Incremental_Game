  using UnityEngine;

public class GameState : MonoBehaviour
{
    [SerializeField] private double _love;
    [SerializeField] private double _cats;
    [SerializeField] private double _lifetimeCats;
    [SerializeField] private double _multiplier = 1.0;
    
    public double Love => _love;
    public double Cats => _cats;
    public double LifetimeCats => _lifetimeCats;
    public double Multiplier => _multiplier; 

    public void AddCats(double amount)
    {
        double gained = amount * _multiplier;
        _cats += gained;
        _lifetimeCats += gained;
        _love += gained; // Example: Each cat gives 1 love
    }

   public bool TrySendLove(double cost)
    {
        if (_love >= cost)
        {
            return false; // Not enough love to send
        }
        _love -= cost;
        return true; // Enough love to send
    }

}
