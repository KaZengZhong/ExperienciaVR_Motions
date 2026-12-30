using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Vortices
{
    /// <summary>
    /// Trigger colocado en la salida del laberinto.
    /// Cuando el jugador lo cruza, deshabilita el movimiento y muestra el mensaje de fin.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class MazeGoalTrigger : MonoBehaviour
    {
        private ProceduralMapGenerator mapGenerator;
        private bool triggered = false;

        public void Init(ProceduralMapGenerator generator)
        {
            mapGenerator = generator;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (triggered) return;
            triggered = true;
            DisableMovement();
            mapGenerator?.OnPlayerReachedGoal();
        }

        private void DisableMovement()
        {
            foreach (var mover in FindObjectsOfType<ActionBasedContinuousMoveProvider>())
                mover.enabled = false;

            foreach (var turner in FindObjectsOfType<ActionBasedContinuousTurnProvider>())
                turner.enabled = false;

            foreach (var snap in FindObjectsOfType<ActionBasedSnapTurnProvider>())
                snap.enabled = false;

            foreach (var em in FindObjectsOfType<EditorMovement>())
                em.enabled = false;

            Debug.Log("[Maze] Movimiento deshabilitado — jugador llegó a la meta.");
        }
    }
}
