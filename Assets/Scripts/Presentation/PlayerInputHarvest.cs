using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHarvest : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Depot playerDepot;
    [SerializeField] private Transform depotTransform;
    [SerializeField] private GameObject go;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                if (hit.collider.TryGetComponent<IResourceNode>(out var node))
                {
                    go.GetComponent<IHarvest>().Collect(node, hit.transform, playerDepot, depotTransform);
                }
            }
        }
    }
}