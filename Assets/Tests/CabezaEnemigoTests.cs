
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class CabezaEnemigoTests
{
    private GameObject enemigo;
    private GameObject cabeza;
    private GameObject jugador;
    private CabezaEnemigo cabezaScript;

    [SetUp]
    public void SetUp()
    {
        // Crear enemigo y su cabeza como objeto hijo.
        enemigo = new GameObject("Enemigo");

        cabeza = new GameObject("Cabeza");
        cabeza.transform.SetParent(enemigo.transform);

        cabezaScript = cabeza.AddComponent<CabezaEnemigo>();
        cabeza.AddComponent<BoxCollider2D>();

        // Crear jugador.
        jugador = new GameObject("Jugador");
        jugador.tag = "Player";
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

    private void SimularColision(Collider2D collider)
    {
        MethodInfo metodo = typeof(CabezaEnemigo).GetMethod(
            "OnTriggerEnter2D",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(metodo);

        metodo.Invoke(cabezaScript, new object[] { collider });
    }

    [UnityTest]
    public IEnumerator OnTriggerEnter2D_PlayerTouchesHead_DestroysEnemy()
    {
        SimularColision(jugador.GetComponent<Collider2D>());

        yield return null;

        Assert.IsTrue(enemigo == null);
    }

    [Test]
    public void OnTriggerEnter2D_OtherObjectTouchesHead_DoesNotDestroyEnemy()
    {
        GameObject otroObjeto = new GameObject("OtroObjeto");
        otroObjeto.AddComponent<BoxCollider2D>();

        SimularColision(otroObjeto.GetComponent<Collider2D>());

        Assert.IsNotNull(enemigo);

        Object.DestroyImmediate(otroObjeto);
    }

    [Test]
    public void OnTriggerEnter2D_PlayerTagIsRequired()
    {
        jugador.tag = "Untagged";

        SimularColision(jugador.GetComponent<Collider2D>());

        Assert.IsNotNull(enemigo);
    }
}
