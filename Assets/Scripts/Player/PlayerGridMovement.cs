using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class PlayerGridMovement : MonoBehaviour
{
    [Header("Movimentação")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float tileSize = 1f;

    [Header("Colisão e Interação")]
    [SerializeField] private LayerMask solidObjectsLayer;
    [SerializeField] private LayerMask interactableLayer;

    private Animator animator;
    private bool isMoving;
    private bool estavaOcupado;
    private Vector3 targetPosition;
    private Vector2 facingDirection = Vector2.down;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        targetPosition = transform.position;
        animator.SetFloat("MoveX", facingDirection.x);
        animator.SetFloat("MoveY", facingDirection.y);
    }

    private void Update()
    {
        bool ocupado = (DialogueManager.Instance != null && DialogueManager.Instance.EstaAberto)
                    || (BattleManager.Instance != null && BattleManager.Instance.EmBatalha)
                    || (GameProgressManager.Instance != null && GameProgressManager.Instance.JogoFinalizado);

        if (ocupado)
        {
            estavaOcupado = true;
            animator.SetBool("IsMoving", false);
            return;
        }

        if (estavaOcupado)
        {
            estavaOcupado = false;
            return;
        }

        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            if ((targetPosition - transform.position).sqrMagnitude <= 0.0001f)
            {
                transform.position = targetPosition;
                isMoving = false;
            }
        }

        if (!isMoving)
        {
            if (TeclaInteracaoPressionada())
            {
                TentarInteragir();
                animator.SetBool("IsMoving", false);
                return;
            }

            Vector2 input = ReadDirectionInput();

            if (input != Vector2.zero)
            {
                facingDirection = input;
                animator.SetFloat("MoveX", input.x);
                animator.SetFloat("MoveY", input.y);

                Vector3 nextPos = transform.position + new Vector3(
                    input.x * tileSize,
                    input.y * tileSize,
                    0f
                );

                if (IsWalkable(nextPos))
                {
                    targetPosition = nextPos;
                    isMoving = true;
                }
            }
        }

        animator.SetBool("IsMoving", isMoving);
    }

    private bool TeclaInteracaoPressionada()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return false;

        return keyboard.eKey.wasPressedThisFrame
            || keyboard.spaceKey.wasPressedThisFrame
            || keyboard.enterKey.wasPressedThisFrame;
    }

    private void TentarInteragir()
    {
        Vector3 pontoFrente = transform.position + new Vector3(
            facingDirection.x * tileSize,
            facingDirection.y * tileSize,
            0f
        );

        Collider2D col = Physics2D.OverlapCircle(pontoFrente, 0.25f, interactableLayer);
        if (col != null && col.TryGetComponent(out NPCController npc))
        {
            npc.Interagir();
        }
    }

    private Vector2 ReadDirectionInput()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return Vector2.zero;

        float x = 0f;
        float y = 0f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x = -1f;
        else if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x = 1f;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) y = 1f;
        else if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) y = -1f;

        if (x != 0f) y = 0f;

        return new Vector2(x, y);
    }

    private bool IsWalkable(Vector3 nextPos)
    {
        return Physics2D.OverlapCircle(nextPos, 0.2f, solidObjectsLayer) == null;
    }
}