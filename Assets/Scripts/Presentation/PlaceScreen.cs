using System;
using System.Collections;
using System.Collections.Generic;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>Drag source/target shared by bag pieces and board slots: reports taps and drags of whichever piece it currently holds.</summary>
    public sealed class PieceDragHandle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        public Func<int> Piece;
        public Action<int, PointerEventData> Begin;
        public Action<int, PointerEventData> Drag;
        public Action<int, PointerEventData> End;
        public Action<int> Click;
        private int _active = -1;

        public void OnBeginDrag(PointerEventData e)
        {
            int p = Piece != null ? Piece() : -1;
            _active = p;
            if (p >= 0 && Begin != null) Begin(p, e);
        }

        public void OnDrag(PointerEventData e)
        {
            if (_active >= 0 && Drag != null) Drag(_active, e);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (_active < 0) return;
            int p = _active;
            _active = -1;
            if (End != null) End(p, e);
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (e.dragging) return;
            int p = Piece != null ? Piece() : -1;
            if (p >= 0 && Click != null) Click(p);
        }
    }

    /// <summary>
    /// "Place it": a full-screen, wordless mode. Highlighted slots on the board are filled by dragging objects out of the bag;
    /// pieces marked with a rotate badge can be tapped to turn. Fire the laser once every slot is filled.
    /// Built entirely in code and opened as an overlay (from the main menu).
    /// </summary>
    public sealed class PlaceScreen : MonoBehaviour
    {
        private const float BoardPx = 760f;
        private static readonly Color Accent = new Color(0.25f, 0.85f, 0.75f, 1f);
        private static readonly Vector2 BoardCenter = new Vector2(-300f, -10f);

        private Action _onClosed;
        private RectTransform _root;
        private RectTransform _boardRoot;
        private RectTransform _slotsRoot;
        private RectTransform _trayRoot;
        private RectTransform _pipsRoot;
        private RectTransform _starsRoot;
        private BoardView _board;
        private Image _feedback;
        private Image _ghost;
        private Button _fireButton;
        private Button _resetButton;
        private Button _nextButton;

        private PlaceRound _round;
        private int _level;
        private int _dragPiece = -1;
        private bool _busy;
        private readonly List<Image> _slotFrames = new List<Image>();
        private readonly List<Image> _trayPieces = new List<Image>();
        private readonly List<Image> _trayBadges = new List<Image>();

        public int Level { get { return _level; } }
        public PlaceRound Round { get { return _round; } }
        public BoardView Board { get { return _board; } }
        public bool IsBusy { get { return _busy; } }
        public int TrayCount { get { return _trayPieces.Count; } }
        public int SlotCount { get { return _slotFrames.Count; } }
        public bool CanFire { get { return _fireButton != null && _fireButton.interactable; } }

        // ------------------------------------------------------------------ persistence (device-local)

        private static string StarKey(int level) { return "place.stars." + level; }
        public static int GetStars(int level) { return PlayerPrefs.GetInt(StarKey(level), 0); }
        public static bool IsUnlocked(int level) { return level == 1 || GetStars(level - 1) > 0; }

        public static int FirstUnsolvedLevel()
        {
            for (int l = 1; l <= PlaceLevels.Count; l++)
                if (GetStars(l) == 0) return l;
            return PlaceLevels.Count;
        }

        // ------------------------------------------------------------------ open / close

        public static PlaceScreen Open(Action onClosed = null, int level = 0)
        {
            var go = new GameObject("PlaceScreen");
            var screen = go.AddComponent<PlaceScreen>();
            screen._onClosed = onClosed;
            screen.Build();
            screen.LoadLevel(level > 0 ? level : FirstUnsolvedLevel());
            return screen;
        }

        public void Close()
        {
            if (_busy) return;
            Action closed = _onClosed;
            _onClosed = null;
            Destroy(gameObject);
            if (closed != null) closed();
        }

        // ------------------------------------------------------------------ construction

        private void Build()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>();
            gameObject.layer = 5;

            _root = (RectTransform)transform;
            Image bg = UiFactory.AddImage(UiFactory.Stretch(UiFactory.Create("Background", _root)), Theme.Background, null, true);
            bg.color = new Color(0.035f, 0.045f, 0.08f, 1f);

            var center = new Vector2(0.5f, 0.5f);

            // Board with its three layers: cells, laser, slot overlay.
            _boardRoot = UiFactory.Place(UiFactory.Create("Board", _root), center, BoardCenter, new Vector2(BoardPx, BoardPx));
            Image frame = UiFactory.AddImage(UiFactory.Stretch(UiFactory.Create("Frame", _boardRoot), -10f), new Color(0.05f, 0.07f, 0.12f, 1f));
            var outline = frame.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(Accent.r, Accent.g, Accent.b, 0.8f);
            outline.effectDistance = new Vector2(3f, -3f);
            RectTransform cells = UiFactory.Stretch(UiFactory.Create("Cells", _boardRoot));
            RectTransform laser = UiFactory.Stretch(UiFactory.Create("Laser", _boardRoot));
            _slotsRoot = UiFactory.Stretch(UiFactory.Create("Slots", _boardRoot));
            _board = _boardRoot.gameObject.AddComponent<BoardView>();
            _board.Configure(cells, laser);

            // Bag area.
            _trayRoot = UiFactory.Place(UiFactory.Create("Bag", _root), center, new Vector2(530f, -10f), new Vector2(420f, 760f));

            // Wordless controls.
            _resetButton = IconButton("ResetButton", ProceduralSprites.RotatorCounter, Theme.ButtonGrey, new Vector2(400f, -470f), 96f);
            _fireButton = IconButton("FireButton", ProceduralSprites.IconPlay, new Color(0.10f, 0.55f, 0.50f, 1f), new Vector2(530f, -470f), 112f);
            _nextButton = IconButton("NextButton", ProceduralSprites.Arrow, Theme.ButtonBlue, new Vector2(660f, -470f), 96f);
            Button close = IconButton("CloseButton", ProceduralSprites.IconCross, Theme.ButtonRed, new Vector2(880f, 470f), 80f);
            UiFactory.SetOnClick(_fireButton, Fire);
            UiFactory.SetOnClick(_resetButton, ResetBoard);
            UiFactory.SetOnClick(_nextButton, NextLevel);
            UiFactory.SetOnClick(close, Close);

            _pipsRoot = UiFactory.Place(UiFactory.Create("Pips", _root), center, new Vector2(BoardCenter.x, 470f), new Vector2(PlaceLevels.Count * 36f, 40f));
            _starsRoot = UiFactory.Place(UiFactory.Create("Stars", _root), center, new Vector2(BoardCenter.x, 425f), new Vector2(200f, 40f));

            RectTransform fb = UiFactory.Place(UiFactory.Create("Feedback", _boardRoot), center, Vector2.zero, new Vector2(300f, 300f));
            _feedback = UiFactory.AddImage(fb, Color.white, ProceduralSprites.IconCheck);
            _feedback.enabled = false;
        }

        private Button IconButton(string name, Sprite icon, Color color, Vector2 pos, float size)
        {
            Text label;
            Button b = UiFactory.MakeButton(_root, name, "", null, 20, color, new Vector2(0.5f, 0.5f), pos, new Vector2(size, size), out label);
            if (label != null) Destroy(label.gameObject);
            RectTransform iconRt = UiFactory.Place(UiFactory.Create("Icon", b.transform), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size * 0.5f, size * 0.5f));
            UiFactory.AddImage(iconRt, Color.white, icon);
            if (icon == ProceduralSprites.Arrow) iconRt.localEulerAngles = new Vector3(0f, 0f, 90f); // the sprite points down; next should point right
            return b;
        }

        // ------------------------------------------------------------------ levels

        public void LoadLevel(int level)
        {
            StopAllCoroutines();
            _busy = false;
            _level = Mathf.Clamp(level, 1, PlaceLevels.Count);
            _round = new PlaceRound(PlaceLevels.ForLevel(GameContext.Catalog, _level));
            _feedback.enabled = false;
            BuildSlots();
            BuildTray();
            BuildPips();
            RefreshAll();
            _board.PlayIntro();
        }

        private float CellPx { get { return BoardPx / _round.Puzzle.Start.Size; } }

        private void BuildSlots()
        {
            UiFactory.DestroyChildren(_slotsRoot);
            _slotFrames.Clear();
            float s = CellPx;
            for (int i = 0; i < _round.Puzzle.Slots.Count; i++)
            {
                int slot = i;
                Pos p = _round.Puzzle.Slots[i];
                RectTransform zone = UiFactory.Place(UiFactory.Create("Slot" + i, _slotsRoot), new Vector2(0f, 1f),
                    new Vector2((p.Col + 0.5f) * s, -(p.Row + 0.5f) * s), new Vector2(s - 4f, s - 4f));
                UiFactory.AddImage(zone, new Color(0f, 0f, 0f, 0f), null, true);
                Image frame = UiFactory.AddImage(UiFactory.Stretch(UiFactory.Create("Frame", zone), 2f), Accent, ProceduralSprites.Frame);
                _slotFrames.Add(frame);
                AttachHandle(zone.gameObject, () => _round.PieceInSlot(slot));
            }
        }

        private void BuildTray()
        {
            UiFactory.DestroyChildren(_trayRoot);
            _trayPieces.Clear();
            _trayBadges.Clear();
            int n = _round.Puzzle.Bag.Count;
            int rows = (n + 1) / 2;
            const float item = 170f;
            const float gap = 190f;
            float top = (rows - 1) * gap * 0.5f;
            for (int i = 0; i < n; i++)
            {
                int piece = i;
                PlacePiece def = _round.Puzzle.Bag[i];
                var pos = new Vector2((i % 2 == 0 ? -1f : 1f) * gap * 0.5f, top - (i / 2) * gap);
                RectTransform cell = UiFactory.Place(UiFactory.Create("Bag" + i, _trayRoot), new Vector2(0.5f, 0.5f), pos, new Vector2(item, item));
                UiFactory.AddImage(cell, new Color(0.10f, 0.13f, 0.20f, 1f), null, true);
                var ol = cell.gameObject.AddComponent<Outline>();
                ol.effectColor = new Color(1f, 1f, 1f, def.Rotatable ? 0.40f : 0.14f);
                ol.effectDistance = new Vector2(2f, -2f);

                RectTransform pieceRt = UiFactory.Place(UiFactory.Create("Piece", cell), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(item * 0.7f, item * 0.7f));
                Image img = UiFactory.AddImage(pieceRt, Color.white);
                _trayPieces.Add(img);

                RectTransform badge = UiFactory.Place(UiFactory.Create("Badge", cell), new Vector2(1f, 1f), new Vector2(-24f, -24f), new Vector2(34f, 34f));
                Image b = UiFactory.AddImage(badge, new Color(1f, 1f, 1f, 0.9f), ProceduralSprites.Rotator);
                b.enabled = def.Rotatable;
                _trayBadges.Add(b);

                AttachHandle(cell.gameObject, () => _round.SlotOfPiece(piece) < 0 ? piece : -1);
            }
        }

        private void AttachHandle(GameObject go, Func<int> piece)
        {
            var handle = go.AddComponent<PieceDragHandle>();
            handle.Piece = () => (_busy || _round.IsSolved) ? -1 : piece();
            handle.Begin = OnDragBegin;
            handle.Drag = OnDragMove;
            handle.End = OnDragEnd;
            handle.Click = OnPieceClicked;
        }

        private void BuildPips()
        {
            UiFactory.DestroyChildren(_pipsRoot);
            float width = (PlaceLevels.Count - 1) * 34f;
            for (int i = 1; i <= PlaceLevels.Count; i++)
            {
                bool current = i == _level;
                bool solved = GetStars(i) > 0;
                bool open = IsUnlocked(i);
                Color c = current ? Accent : (solved ? Theme.Green : new Color(Accent.r, Accent.g, Accent.b, open ? 0.6f : 0.25f));
                float size = current ? 24f : 16f;
                RectTransform rt = UiFactory.Place(UiFactory.Create("Pip" + i, _pipsRoot), new Vector2(0.5f, 0.5f),
                    new Vector2(-width / 2f + (i - 1) * 34f, 0f), new Vector2(size, size));
                UiFactory.AddImage(rt, c, (solved || current) ? ProceduralSprites.Dot : ProceduralSprites.DotHollow, open);
                if (!current && open)
                {
                    int target = i;
                    var btn = rt.gameObject.AddComponent<Button>();
                    UiFactory.SetOnClick(btn, () => { if (!_busy) LoadLevel(target); });
                }
            }
            UiFactory.BuildStars(_starsRoot, GetStars(_level), 30f, 8f);
        }

        // ------------------------------------------------------------------ drawing

        /// <summary>Redraws board, slot highlights, bag and controls from the round's state.</summary>
        private void RefreshAll()
        {
            Func<Pos, bool> badge = p =>
            {
                int piece = _round.PieceInSlot(_round.SlotIndexAt(p));
                return piece >= 0 && _round.Puzzle.Bag[piece].Rotatable && !_round.IsSolved;
            };
            _board.Show(_round.Grid);
            _board.ClickFilter = p => false;
            _board.SetTargets(_round.Puzzle.Targets, Theme.Orange, false);
            _board.SetTappableBadges(badge);
            _board.BeamColor = Color.Lerp(Theme.Laser, Accent, 0.30f);

            for (int i = 0; i < _trayPieces.Count; i++)
            {
                PlacePiece def = _round.Puzzle.Bag[i];
                Image img = _trayPieces[i];
                bool inHand = _dragPiece == i;
                bool onBoard = _round.SlotOfPiece(i) >= 0;
                img.enabled = !onBoard && !inHand && ObjectVisuals.IsDrawn(def.Type);
                Orientation o = _round.OrientationOf(i);
                img.sprite = ObjectVisuals.SpriteFor(def.Type, 0, false);
                img.color = ObjectVisuals.TintFor(def.Type, 0);
                img.rectTransform.localEulerAngles = new Vector3(0f, 0f, -90f * ObjectVisuals.QuarterTurns(def.Type, o));
                _trayBadges[i].enabled = def.Rotatable && !onBoard && !inHand;
            }

            bool locked = _round.IsSolved;
            _fireButton.interactable = !_busy && !locked && _round.AllFilled && _dragPiece < 0;
            _resetButton.interactable = !_busy && !locked;
            _nextButton.gameObject.SetActive(_level < PlaceLevels.Count && IsUnlocked(_level + 1));
        }

        private void Update()
        {
            // Empty slots breathe so the player can see where things go; filled ones settle.
            float pulse = 0.45f + 0.55f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4.5f));
            for (int i = 0; i < _slotFrames.Count; i++)
            {
                bool filled = _round != null && _round.PieceInSlot(i) >= 0;
                Color c = filled ? Theme.Green : Accent;
                _slotFrames[i].color = new Color(c.r, c.g, c.b, filled ? 0.45f : pulse);
            }

            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard == null || _busy) return;
            if (keyboard.escapeKey.wasPressedThisFrame) Close();
            else if (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame) Fire();
            else if (keyboard.backspaceKey.wasPressedThisFrame || keyboard.rKey.wasPressedThisFrame) ResetBoard();
        }

        // ------------------------------------------------------------------ dragging

        private void OnDragBegin(int piece, PointerEventData e)
        {
            if (_busy || _round.IsSolved) return;
            int slot = _round.SlotOfPiece(piece);
            if (slot >= 0) _round.Remove(slot);
            _dragPiece = piece;

            PlacePiece def = _round.Puzzle.Bag[piece];
            float size = CellPx * 0.9f;
            RectTransform g = UiFactory.Place(UiFactory.Create("Ghost", _root), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size));
            _ghost = UiFactory.AddImage(g, ObjectVisuals.TintFor(def.Type, 0), ObjectVisuals.SpriteFor(def.Type, 0, false));
            g.localEulerAngles = new Vector3(0f, 0f, -90f * ObjectVisuals.QuarterTurns(def.Type, _round.OrientationOf(piece)));
            g.SetAsLastSibling();
            MoveGhost(e);
            SoundPlayer.PlayTick(true);
            RefreshAll();
        }

        private void OnDragMove(int piece, PointerEventData e)
        {
            MoveGhost(e);
        }

        private void MoveGhost(PointerEventData e)
        {
            if (_ghost == null) return;
            Vector2 local;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_root, e.position, null, out local))
                ((RectTransform)_ghost.transform).anchoredPosition = local;
        }

        private void OnDragEnd(int piece, PointerEventData e)
        {
            if (_ghost != null) Destroy(_ghost.gameObject);
            _ghost = null;
            _dragPiece = -1;

            Pos? cell = CellUnder(e.position);
            int slot = cell.HasValue ? _round.SlotIndexAt(cell.Value) : -1;
            if (slot >= 0 && _round.Place(piece, slot)) SoundPlayer.PlayPop();
            RefreshAll();
        }

        /// <summary>The board cell under a screen point, or null when the point is off the board.</summary>
        private Pos? CellUnder(Vector2 screen)
        {
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_slotsRoot, screen, null, out local)) return null;
            float s = CellPx;
            int col = Mathf.FloorToInt((local.x + BoardPx * 0.5f) / s);
            int row = Mathf.FloorToInt((BoardPx * 0.5f - local.y) / s);
            int n = _round.Puzzle.Start.Size;
            if (row < 0 || col < 0 || row >= n || col >= n) return null;
            return new Pos(row, col);
        }

        private void OnPieceClicked(int piece)
        {
            if (_busy || _round.IsSolved) return;
            if (_round.Rotate(piece))
            {
                SoundPlayer.PlayTap();
                RefreshAll();
            }
        }

        // ------------------------------------------------------------------ play

        public void ResetBoard()
        {
            if (_busy || _round.IsSolved) return;
            _round.Reset();
            _feedback.enabled = false;
            SoundPlayer.PlayTick(false);
            RefreshAll();
        }

        public void NextLevel()
        {
            if (_busy || _level >= PlaceLevels.Count || !IsUnlocked(_level + 1)) return;
            LoadLevel(_level + 1);
        }

        public void Fire()
        {
            if (_busy || _round.IsSolved || !_round.AllFilled || _dragPiece >= 0) return;
            _busy = true;
            RefreshAll();
            StartCoroutine(ShotRoutine(_round.Fire()));
        }

        private IEnumerator ShotRoutine(SimulationResult shot)
        {
            _feedback.enabled = false;
            yield return _board.PlayShot(shot, _round.Puzzle.Targets);
            if (_round.IsSolved)
            {
                int stars = _round.Stars;
                if (stars > GetStars(_level))
                {
                    PlayerPrefs.SetInt(StarKey(_level), stars);
                    PlayerPrefs.Save();
                }
                ShowFeedback(ProceduralSprites.IconCheck, Theme.Green);
                SoundPlayer.PlayFanfare();
                _busy = false;
                BuildPips();
                RefreshAll();
                _board.SetTargets(_round.Puzzle.Targets, Theme.Green, false);
                yield break;
            }

            ShowFeedback(ProceduralSprites.IconCross, shot.IsValid ? Theme.Orange : Theme.Red);
            SoundPlayer.PlayAnswer(false);
            yield return new WaitForSecondsRealtime(0.7f);
            _feedback.enabled = false;
            _busy = false;
            RefreshAll(); // clears the laser; the arrangement stays so it can be adjusted
        }

        private void ShowFeedback(Sprite sprite, Color color)
        {
            _feedback.sprite = sprite;
            _feedback.color = new Color(color.r, color.g, color.b, 0.9f);
            _feedback.enabled = true;
        }
    }
}
