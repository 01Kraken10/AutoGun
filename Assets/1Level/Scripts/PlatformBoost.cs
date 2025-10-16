using UnityEngine;

public class BoostPlatform : MonoBehaviour
{
    public enum BoostType { Speed, Jump }
    public BoostType boostType = BoostType.Speed;

    public float boostAmount = 10f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player != null)
        {
            ApplyBoost(player, true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player != null)
        {
            ApplyBoost(player, false);
        }
    }

    void ApplyBoost(PlayerMovement player, bool enable)
    {
        if (boostType == BoostType.Speed)
        {
            player.speed += enable ? boostAmount : -boostAmount;
        }
        else if (boostType == BoostType.Jump)
        {
            player.jumpHeight += enable ? boostAmount : -boostAmount;
        }
    }
}
