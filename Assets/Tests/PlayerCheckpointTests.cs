
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class PlayerCheckpointTests
{
    private GameObject player;
    private Rigidbody2D playerRb;
    private PlayerHealth health;
    private PlayerMovement movement;
    private PlayerCheckpoint checkpoint;

    [SetUp]
    public void SetUp()
    {
        player = new GameObject("PlayerCheckpoint_Test");

        // Componentes necesarios para el jugador
        playerRb = player.AddComponent<Rigidbody2D>();
        health = player.AddComponent<PlayerHealth>();
        movement = player.AddComponent<PlayerMovement>();
        checkpoint = player.AddComponent<PlayerCheckpoint>();
    }

    [TearDown]
    public void TearDown()
    {
        if (player != null)
            Object.DestroyImmediate(player);
    }

    [Test]
    public void ActivateCheckpoint_SavesPosition()
    {
        Vector3 position = new Vector3(5f, 10f, 0f);

        ExpectActivationWithoutLava(3);

        checkpoint.ActivateCheckpoint(position);

        Assert.IsTrue(checkpoint.HasCheckpoint);
        Assert.AreEqual(position, checkpoint.LastCheckpointPosition);
    }

    [Test]
    public void ActivateCheckpoint_SavesCurrentHealth()
    {
        health.TakeDamage(1);

        ExpectActivationWithoutLava(2);

        checkpoint.ActivateCheckpoint(new Vector3(3f, 8f, 0f));

        Assert.AreEqual(2, checkpoint.HealthAtCheckpoint);
    }

    [Test]
    public void ActivateCheckpoint_SavesCollectedMinerals()
    {
        ExpectActivationWithoutLava(3);

        checkpoint.ActivateCheckpoint(new Vector3(2f, 5f, 0f));

        CollectionAssert.AreEqual(
            MineralCheckpointId.ObtenerRecogidos(),
            checkpoint.MineralesEnCheckpoint
        );
    }

    [Test]
    public void ActivateCheckpoint_DoesNotActivateWhenPlayerIsDead()
    {
        health.KillInstantly();

        checkpoint.ActivateCheckpoint(new Vector3(5f, 10f, 0f));

        Assert.IsFalse(checkpoint.HasCheckpoint);
        Assert.AreEqual(Vector3.zero, checkpoint.LastCheckpointPosition);
    }

    [Test]
    public void ActivateCheckpoint_WithoutLava_DoesNotSaveLavaState()
    {
        ExpectActivationWithoutLava(3);

        checkpoint.ActivateCheckpoint(new Vector3(5f, 10f, 0f));

        Assert.IsTrue(checkpoint.HasCheckpoint);
        Assert.IsFalse(checkpoint.HasLavaState);
    }

    [Test]
    public void ActivateCheckpoint_UpdatesPreviousCheckpoint()
    {
        Vector3 firstPosition = new Vector3(2f, 5f, 0f);
        Vector3 secondPosition = new Vector3(8f, 15f, 0f);

        ExpectActivationWithoutLava(3);
        checkpoint.ActivateCheckpoint(firstPosition);

        ExpectActivationWithoutLava(3);
        checkpoint.ActivateCheckpoint(secondPosition);

        Assert.IsTrue(checkpoint.HasCheckpoint);
        Assert.AreEqual(secondPosition, checkpoint.LastCheckpointPosition);
    }

    [Test]
    public void ActivateCheckpoint_SavesHealthAfterMultipleDamages()
    {
        // Aplicamos dos puntos de dano en un unico impacto
        health.TakeDamage(2);

        Assert.AreEqual(1, health.CurrentHealth);

        ExpectActivationWithoutLava(1);

        checkpoint.ActivateCheckpoint(new Vector3(4f, 12f, 0f));

        Assert.AreEqual(1, checkpoint.HealthAtCheckpoint);
    }

    [Test]
    public void ActivateCheckpoint_DoesNotChangePositionWhenPlayerIsDead()
    {
        Vector3 firstPosition = new Vector3(2f, 5f, 0f);

        ExpectActivationWithoutLava(3);
        checkpoint.ActivateCheckpoint(firstPosition);

        health.KillInstantly();

        checkpoint.ActivateCheckpoint(new Vector3(10f, 20f, 0f));

        Assert.AreEqual(firstPosition, checkpoint.LastCheckpointPosition);
    }

    private void ExpectActivationWithoutLava(int expectedHealth)
    {
        LogAssert.Expect(
            LogType.Warning,
            "No hay ninguna lava asignada al checkpoint."
        );

        LogAssert.Expect(
            LogType.Log,
            "Checkpoint activado con " + expectedHealth +
            " corazones. Lava guardada: False"
        );
    }
}
