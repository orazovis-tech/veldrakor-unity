using UnityEngine;

namespace Veldrakor.Runtime
{
    public sealed class VeldrakorBootstrap : MonoBehaviour
    {
        [SerializeField] private string projectStage = "Unity port bootstrap";

        public string ProjectStage => projectStage;
    }
}

