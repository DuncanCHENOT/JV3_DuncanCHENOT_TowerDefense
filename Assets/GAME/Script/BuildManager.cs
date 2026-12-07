using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BuildManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private CameraController cameraController;
    
    private TurretData selectedTurret;   
    private TurretSupport hoveredSupport;
    private bool pressOnMap = false;
    public bool bIsSelling = false;
    private void Update()
    {
        Pointer pointer = Pointer.current;
        if (pointer != null) return;

        if (pointer.press.wasPressedThisFrame)
        {
            pressOnMap = true;
        }
        
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            pressOnMap = false;
            SetHoveredSupport(null);
            return;
        }

        if (cameraController.IsPinching())
        {
            pressOnMap = false;
        }
        
        Ray ray = Camera.main.ScreenPointToRay(pointer.position.ReadValue());
        TurretSupport support = null;
        if (Physics.Raycast(ray, out RaycastHit hit, 500f))
        {
            support = hit.collider.GetComponent<TurretSupport>();
        }
        SetHoveredSupport(support);
        if (hoveredSupport != null && pressOnMap && pointer.press.wasPressedThisFrame)
        {
            Build(hoveredSupport);
        }
    }

    public void SetSelling(bool isSelling)
    {
        bIsSelling = isSelling;
        selectedTurret = null;
    }
    private void SetHoveredSupport(TurretSupport newSupport)
    {
        if (newSupport == hoveredSupport) return;
        if (hoveredSupport != null)
        {
            hoveredSupport.StopHover();
        }
        hoveredSupport = newSupport;
        if (hoveredSupport != null)
        {
            hoveredSupport.Hover();
        }
    }
    
    public void SelectTurret(TurretData data)
    {
        selectedTurret = data;
        uiManager.ShowMessage(data.GetTurretName() + " sélectionnée (" + data.GetCost() + " $)");
    }

    private void Build(TurretSupport support)
    {
        if (selectedTurret == null)
        {
            if (support.HasTurret() && bIsSelling)
            {
                support.SellTurret();
                uiManager.ShowMessage("Tourelle vendue !");
                return;
            }
            uiManager.ShowMessage("Choisis d'abord une tourelle !");
            return;
        }

        if (support.HasTurret())
        {
            uiManager.ShowMessage("Il y a déjà une tourelle ici !");
            return;
        }
        
        if (gameManager.Spend(selectedTurret.GetCost()) == false)
        {
            uiManager.ShowMessage("Pas assez d'argent !");
            return;
        }

        support.BuildTurret(selectedTurret);
        support.Hover();
    }
}
