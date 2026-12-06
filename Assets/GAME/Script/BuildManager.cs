using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BuildManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private UIManager uiManager;
    
    private TurretData selectedTurret;   
    private TurretSupport hoveredSupport;
    public bool bIsSelling = false;
    private void Update()
    {
        if (Mouse.current == null) return;
        
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            SetHoveredSupport(null);
            return;
        }
        
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        TurretSupport support = null;
        if (Physics.Raycast(ray, out RaycastHit hit, 500f))
        {
            support = hit.collider.GetComponent<TurretSupport>();
        }
        SetHoveredSupport(support);
        if (hoveredSupport != null && Mouse.current.leftButton.wasPressedThisFrame)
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
