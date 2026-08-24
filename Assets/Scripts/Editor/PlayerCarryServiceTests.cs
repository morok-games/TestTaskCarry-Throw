using NUnit.Framework;
using UnityEngine;

public class PlayerCarryServiceTests
{
    private const uint CarrierId = 1;
    private const uint TargetId = 2;
    private const uint BystanderId = 3;

    private const double Now = 100;

    private GameConfig _config;
    private PlayerCarryService _service;

    private class FakeActor : IActor
    {
        public uint NetId { get; set; }
        public Vector3 Position { get; set; }
        public uint CarryingNetId { get; set; }
        public uint CarriedByNetId { get; set; }
        public double LastThrownTime { get; set; } = double.NegativeInfinity;
    }

    [SetUp]
    public void SetUp()
    {
        _config = ScriptableObject.CreateInstance<GameConfig>();
        _config.carryRange = 2f;
        _config.throwCooldown = 1f;

        _service = new PlayerCarryService(_config);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_config);
    }

    private static FakeActor Actor(uint netId, float x = 0f)
    {
        return new FakeActor { NetId = netId, Position = new Vector3(x, 0f, 0f) };
    }

    [Test]
    public void RejectsCarryWhenPlayersAreOutOfRange()
    {
        FakeActor carrier = Actor(CarrierId);

        Assert.IsFalse(
            _service.ValidateCarryRequest(carrier, Actor(TargetId, 3f), Now),
            "a target past the carry range must be refused");

        Assert.IsTrue(
            _service.ValidateCarryRequest(carrier, Actor(TargetId, 1f), Now),
            "a target within range must be allowed");
    }

    [Test]
    public void RejectsCarryWhenEitherPlayerIsInAnIncompatibleCarryState()
    {
        FakeActor freeCarrier = Actor(CarrierId);
        FakeActor freeTarget = Actor(TargetId, 1f);

        Assert.IsTrue(
            _service.ValidateCarryRequest(freeCarrier, freeTarget, Now),
            "two free players in range must be allowed");

        FakeActor busyCarrier = Actor(CarrierId);
        busyCarrier.CarryingNetId = BystanderId;

        Assert.IsFalse(
            _service.ValidateCarryRequest(busyCarrier, freeTarget, Now),
            "a carrier cannot start a second carry");

        FakeActor carriedCarrier = Actor(CarrierId);
        carriedCarrier.CarriedByNetId = BystanderId;

        Assert.IsFalse(
            _service.ValidateCarryRequest(carriedCarrier, freeTarget, Now),
            "a carried player cannot carry someone else");
    }

    [Test]
    public void RejectsThrowRequestedBySomeoneOtherThanTheCarrier()
    {
        FakeActor carrier = Actor(CarrierId);
        FakeActor target = Actor(TargetId, 1f);
        _service.ApplyCarry(carrier, target);

        Assert.IsTrue(
            _service.ValidateThrowRequest(carrier, target),
            "the actual carrier must be allowed to throw");

        Assert.IsFalse(
            _service.ValidateThrowRequest(Actor(BystanderId, 1f), target),
            "a bystander cannot throw a player carried by someone else");
    }

    [Test]
    public void ClearsBothPlayersCarryStateAfterThrow()
    {
        FakeActor carrier = Actor(CarrierId);
        FakeActor target = Actor(TargetId, 1f);
        _service.ApplyCarry(carrier, target);

        _service.ApplyThrow(carrier, target, Now);

        Assert.AreEqual(0u, carrier.CarryingNetId, "the carrier must hold nobody");
        Assert.AreEqual(0u, target.CarriedByNetId, "the thrown player must be released");
    }

    [Test]
    public void EnforcesPostThrowCooldown()
    {
        FakeActor carrier = Actor(CarrierId);
        FakeActor target = Actor(TargetId, 1f);
        _service.ApplyCarry(carrier, target);
        _service.ApplyThrow(carrier, target, Now);

        Assert.IsFalse(
            _service.ValidateCarryRequest(carrier, target, Now),
            "a player cannot be re-carried the instant they are thrown");

        Assert.IsTrue(
            _service.ValidateCarryRequest(carrier, target, Now + _config.throwCooldown),
            "the player becomes carryable again once the cooldown elapses");
    }
}
