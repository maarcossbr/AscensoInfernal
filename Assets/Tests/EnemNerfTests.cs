
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EnemNerfTests
{
    private GameObject enemigo;
    private GameObject jugador;

    private Rigidbody2D enemigoRb;
    private Rigidbody2D jugadorRb;

    private enem_nerf enemigoScript;
    private PlayerMovement playerMovement;

    [SetUp]
    public void SetUp()
    {
        // Crear enemigo.
        enemigo = new GameObject("EnemigoNerf");

        enemigoRb = enemigo.AddComponent<Rigidbody2D>();
        enemigoRb.gravityScale = 0f;

        enemigoScript = enemigo.AddComponent<enem_nerf>();

        enemigoScript.velocidad = 2f;
        enemigoScript.distancia = 2f;

        // Ejecutar Start para guardar la posicion inicial.
        EjecutarMetodoPrivado(
            enemigoScript,
            typeof(enem_nerf),
            "Start"
        );

        // Evitar ejecuciones automaticas de FixedUpdate.
        enemigoScript.enabled = false;

        // Crear jugador.
        jugador = new GameObject("Jugador");

        jugadorRb = jugador.AddComponent<Rigidbody2D>();
        jugadorRb.gravityScale = 0f;

        playerMovement = jugador.AddComponent<PlayerMovement>();

        jugador.AddComponent<BoxCollider2D>();
    }

    [TearDown]
    public void TearDown()
    {
        if (enemigo != null)
            Object.Destroy(enemigo);

        if (jugador != null)
            Object.Destroy(jugador);
    }

    private void EjecutarMetodoPrivado(
        object instancia,
        System.Type tipo,
        string nombre)
    {
        MethodInfo metodo = tipo.GetMethod(
            nombre,
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(
            metodo,
            "No se encontro el metodo " + nombre
        );

        metodo.Invoke(instancia, null);
    }

    private void EstablecerCampo(
        object instancia,
        System.Type tipo,
        string nombre,
        object valor)
    {
        FieldInfo campo = tipo.GetField(
            nombre,
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(campo);

        campo.SetValue(instancia, valor);
    }

    private object ObtenerCampo(
        object instancia,
        System.Type tipo,
        string nombre)
    {
        FieldInfo campo = tipo.GetField(
            nombre,
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(campo);

        return campo.GetValue(instancia);
    }

    private void SimularColision(GameObject objetivo)
    {
        MethodInfo metodo = typeof(enem_nerf).GetMethod(
            "OnTriggerEnter2D",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(metodo);

        metodo.Invoke(
            enemigoScript,
            new object[] { objetivo.GetComponent<Collider2D>() }
        );
    }

    [UnityTest]
    public IEnumerator FixedUpdate_MovesToTheLeftInitially()
    {
        Vector2 posicionInicial = enemigoRb.position;

        EjecutarMetodoPrivado(
            enemigoScript,
            typeof(enem_nerf),
            "FixedUpdate"
        );

        yield return new WaitForFixedUpdate();

        Assert.Less(
            enemigoRb.position.x,
            posicionInicial.x
        );
    }

    [Test]
    public void FixedUpdate_ChangesDirectionAtLeftLimit()
    {
        enemigoRb.position = new Vector2(-2f, 0f);

        EstablecerCampo(
            enemigoScript,
            typeof(enem_nerf),
            "izq",
            true
        );

        EjecutarMetodoPrivado(
            enemigoScript,
            typeof(enem_nerf),
            "FixedUpdate"
        );

        Assert.IsFalse(
            (bool)ObtenerCampo(
                enemigoScript,
                typeof(enem_nerf),
                "izq"
            )
        );
    }

    [UnityTest]
    public IEnumerator OnTriggerEnter2D_PlayerTouchesEnemy_BlocksJump()
    {
        EstablecerCampo(
            enemigoScript,
            typeof(enem_nerf),
            "duracionBloqueoSalto",
            0.2f
        );

        SimularColision(jugador);

        yield return null;

        Assert.IsTrue(
            (bool)ObtenerCampo(
                playerMovement,
                typeof(PlayerMovement),
                "saltoBloqueado"
            )
        );
    }

    [UnityTest]
    public IEnumerator OnTriggerEnter2D_NonPlayer_DoesNotBlockJump()
    {
        GameObject otroObjeto = new GameObject("OtroObjeto");

        otroObjeto.AddComponent<BoxCollider2D>();

        SimularColision(otroObjeto);

        yield return null;

        Assert.IsFalse(
            (bool)ObtenerCampo(
                playerMovement,
                typeof(PlayerMovement),
                "saltoBloqueado"
            )
        );

        Object.Destroy(otroObjeto);
    }

    [UnityTest]
    public IEnumerator PlayerMovement_BlockedJump_UnlocksAfterDuration()
    {
        playerMovement.BloquearSaltoTemporal(0.1f);

        yield return null;

        Assert.IsTrue(
            (bool)ObtenerCampo(
                playerMovement,
                typeof(PlayerMovement),
                "saltoBloqueado"
            )
        );

        yield return new WaitForSeconds(0.2f);

        Assert.IsFalse(
            (bool)ObtenerCampo(
                playerMovement,
                typeof(PlayerMovement),
                "saltoBloqueado"
            )
        );
    }

    [UnityTest]
    public IEnumerator OnTriggerEnter2D_PlayerWithoutMovement_DoesNotThrow()
    {
        GameObject jugadorSinMovimiento =
            new GameObject("JugadorSinMovimiento");

        jugadorSinMovimiento.AddComponent<BoxCollider2D>();

        Assert.DoesNotThrow(() =>
        {
            SimularColision(jugadorSinMovimiento);
        });

        yield return null;

        Object.Destroy(jugadorSinMovimiento);
    }
}
