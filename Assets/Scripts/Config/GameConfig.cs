using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Config/Game Config")]
public class GameConfig : ScriptableObject
{
    [Header("Carry")]
    public float carryRange = 2f;

    [Header("Throw")]
    public float throwForwardForce = 8f;
    public float throwUpwardForce = 2f;
    public float throwCooldown = 1f;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float turnSpeed = 3f;

    [Header("Movement validation")]
    [Tooltip("Fastest speed the server considers possible for a player.")]
    public float maxValidatedSpeed = 20f;

    [Tooltip("Slack added to every allowance to absorb position quantisation and jitter, in metres.")]
    public float positionTolerance = 0.5f;

    [Tooltip("Minimum time between the corrective teleports the server sends to a client whose positions keep failing validation.")]
    public float positionCorrectionInterval = 1f;
}