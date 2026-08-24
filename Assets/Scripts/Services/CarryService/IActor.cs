using UnityEngine;

public interface IActor
{
    uint NetId { get; }
    Vector3 Position { get; }
    uint CarryingNetId { get; set; }
    uint CarriedByNetId { get; set; }
    double LastThrownTime { get; set; }
}
