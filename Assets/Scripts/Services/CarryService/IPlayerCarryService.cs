using UnityEngine;

public interface IPlayerCarryService
{
    public bool ValidateCarryRequest(IActor self, IActor target, double now);
    public bool ValidateThrowRequest(IActor self, IActor target);
    public void ApplyCarry(IActor self, IActor target);
    public void ApplyThrow(IActor self, IActor target, double now);
    public Vector3 CalculateThrowVelocity(Vector3 forward);
    public void ReleaseCarry(IActor self, IActor other);
}
