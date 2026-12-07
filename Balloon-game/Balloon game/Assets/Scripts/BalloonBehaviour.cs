using UnityEngine;
using Oculus.Interaction;

public class BalloonBehaviour : MonoBehaviour
{
    private Grabbable grabbable;
    private BalloonSpawner spawner;

    void Start()
    {
        // On r�cup�re le composant Grabbable sur le m�me objet
        grabbable = GetComponent<Grabbable>();

        // On retrouve le spawner dans la sc�ne
        spawner = FindAnyObjectByType<BalloonSpawner>();

        // On s�abonne � l��v�nement �grab� et �release�
        grabbable.WhenPointerEventRaised += OnPointerEvent;
    }

    private void OnPointerEvent(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select) // The object is caught
        {
            // Makes the balloon disappear
            Destroy(gameObject);

            GameManager.instance.score += 1;

            Debug.Log(GameManager.instance.score);

            // Makes a new balloon appear with the spawner
            if (spawner != null)
            {
                spawner.SpawnBalloon();
            }
        }
    }
}
