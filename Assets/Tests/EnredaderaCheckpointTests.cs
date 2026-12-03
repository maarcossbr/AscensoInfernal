
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class EnredaderaCheckpointTests
{
    private GameObject enredadera;
    private GameObject jugador;
    private GameObject colliderJugador;

    private Rigidbody2D jugadorRb;
    private PlayerCheckpoint checkpoint;
    private EnredaderaCheckpoint enredaderaScript;

    [SetUp]
    public void SetUp()
    {
        // Crear enredadera.
        enredadera = new GameObject("Enredadera");

        enredaderaScript = enredadera.AddComponent<EnredaderaCheckpoint>();
        enredadera.AddComponent<BoxCollider2D>();

        // Crear jugador.
        jugador = new GameObject("Jugador");

        jugadorRb = jugador.AddComponent<Rigidbody2D>();
        jugadorRb.gravityScale = 0f;

        jugador.AddComponent<PlayerHealth>();
        jugador.AddComponent<PlayerMovement>();

        checkpoint = jugador.AddComponent<PlayerCheckpoint>();

        // Crear collider del jugador.
        colliderJugador = new GameObject("ColliderJugador");
        colliderJugador.transform.SetParent(jugador.transform);

        colliderJugador.AddComponent<BoxCollider2D>();
    }

    [TearDown]
    public void TearDown()
    {
        if (enredadera != null)
            Object.DestroyImmediate(enredadera);

        if (jugador != null)
            Object.DestroyImmediate(jugador);
    }

    private void SimularColision(GameObject objetivo)
    {
        MethodInfo metodo = typeof(EnredaderaCheckpoint).GetMethod(
            "OnTriggerEnter2D",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(metodo);

        metodo.Invoke(
            enredaderaScript,
            new object[] { objetivo.GetComponent<Collider2D>() }
        );
    }

    private void ActivarCheckpoint(Vector3 posicion)
    {
        checkpoint.ActivateCheckpoint(posicion);
    }

    [Test]
    public void OnTriggerEnter2D_PlayerTouchesVine_ReturnsToCheckpoint()
    {
        Vector3 posicionCheckpoint = new Vector3(5f, 10f, 0f);

        ActivarCheckpoint(posicionCheckpoint);

        jugadorRb.position = new Vector2(20f, 30f);

        SimularColision(colliderJugador);

        Assert.AreEqual(
            posicionCheckpoint.x,
            jugadorRb.position.x,
            0.01f
        );

        Assert.AreEqual(
            posicionCheckpoint.y,
            jugadorRb.position.y,
            0.01f
        );
    }

    [Test]
    public void OnTriggerEnter2D_PlayerWithoutCheckpoint_DoesNotMove()
    {
        jugadorRb.position = new Vector2(20f, 30f);

        SimularColision(colliderJugador);

        Assert.AreEqual(20f, jugadorRb.position.x, 0.01f);
        Assert.AreEqual(30f, jugadorRb.position.y, 0.01f);
    }

    [Test]
    public void OnTriggerEnter2D_PlayerTouchesVine_ResetsLinearVelocity()
    {
        ActivarCheckpoint(new Vector3(5f, 10f, 0f));

        jugadorRb.linearVelocity = new Vector2(8f, -5f);

        SimularColision(colliderJugador);

        Assert.AreEqual(
            Vector2.zero,
            jugadorRb.linearVelocity
        );
    }

    [Test]
    public void OnTriggerEnter2D_PlayerTouchesVine_ResetsAngularVelocity()
    {
        ActivarCheckpoint(new Vector3(5f, 10f, 0f));

        jugadorRb.angularVelocity = 90f;

        SimularColision(colliderJugador);

        Assert.AreEqual(
            0f,
            jugadorRb.angularVelocity,
            0.01f
        );
    }

    [Test]
    public void OnTriggerEnter2D_ObjectWithoutCheckpoint_DoesNotThrow()
    {
        GameObject otroObjeto = new GameObject("OtroObjeto");

        otroObjeto.AddComponent<BoxCollider2D>();

        Assert.DoesNotThrow(() =>
        {
            SimularColision(otroObjeto);
        });

        Object.DestroyImmediate(otroObjeto);
    }

    [Test]
    public void OnTriggerEnter2D_ChildCollider_FindsParentCheckpoint()
    {
        Vector3 posicionCheckpoint = new Vector3(7f, 15f, 0f);

        ActivarCheckpoint(posicionCheckpoint);

        jugadorRb.position = new Vector2(30f, 40f);

        // El collider esta en un objeto hijo.
        SimularColision(colliderJugador);

        Assert.AreEqual(
            posicionCheckpoint.x,
            jugadorRb.position.x,
            0.01f
        );

        Assert.AreEqual(
            posicionCheckpoint.y,
            jugadorRb.position.y,
            0.01f
        );
    }
}
