using UnityEngine;

public class PlayerCarryService : IPlayerCarryService
{
    private readonly GameConfig _config;

    public PlayerCarryService(GameConfig config)
    {
        _config = config;
    }

    public bool ValidateCarryRequest(IActor self, IActor target, double now)
    {
        if (self == null || target == null)
        {
            return false;
        }

        if (self.NetId == target.NetId)
        {
            return false;
        }

        if (self.CarriedByNetId != 0 || self.CarryingNetId != 0)
        {
            return false;
        }

        if (target.CarriedByNetId != 0 || target.CarryingNetId != 0)
        {
            return false;
        }

        if (now < target.LastThrownTime + _config.throwCooldown)
        {
            return false;
        }

        if (Vector3.Distance(self.Position, target.Position) > _config.carryRange)
        {
            return false;
        }

        return true;
    }

    public bool ValidateThrowRequest(IActor self, IActor target)
    {
        if (self == null || target == null)
        {
            return false;
        }

        if (self.CarryingNetId != target.NetId)
        {
            return false;
        }

        if (target.CarriedByNetId != self.NetId)
        {
            return false;
        }

        return true;
    }

    public void ApplyCarry(IActor self, IActor target)
    {
        self.CarryingNetId = target.NetId;
        target.CarriedByNetId = self.NetId;
    }

    public void ApplyThrow(IActor self, IActor target, double now)
    {
        self.CarryingNetId = 0;
        target.CarriedByNetId = 0;
        target.LastThrownTime = now;
    }

    public Vector3 CalculateThrowVelocity(Vector3 forward)
    {
        return forward * _config.throwForwardForce + Vector3.up * _config.throwUpwardForce;
    }

    public void ReleaseCarry(IActor self, IActor other)
    {
        if (self == null || other == null)
        {
            return;
        }

        if (self.CarryingNetId == other.NetId)
        {
            self.CarryingNetId = 0;
            other.CarriedByNetId = 0;
        }
        else if (self.CarriedByNetId == other.NetId)
        {
            self.CarriedByNetId = 0;
            other.CarryingNetId = 0;
        }
    }
}
