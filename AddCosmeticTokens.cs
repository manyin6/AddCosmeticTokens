using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace AddCosmeticTokens
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class AddCosmeticTokensPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "yue.AddCosmeticTokens";
        public const string PluginName = "AddCosmeticTokens";
        public const string PluginVersion = "1.0.1";

        private const int MaxPerClick = 200;

        private static readonly FieldInfo TokensField = AccessTools.Field(typeof(MetaManager), "cosmeticTokens");

        private ConfigEntry<KeyCode> openKey;
        private ConfigEntry<int> amount;

        private bool promptOpen;
        private bool releaseGui;
        private int selectIndex;
        private string amountText = "10";
        private string statusText = "";
        private float cooldownUntil;
        private Font uiFont;
        private GUIStyle boxStyle;
        private GUIStyle titleStyle;
        private GUIStyle labelStyle;
        private GUIStyle amountStyle;
        private GUIStyle buttonStyle;
        private GUIStyle selectedButtonStyle;

        private void Awake()
        {
            openKey = Config.Bind(
                "General",
                "OpenKey",
                KeyCode.F8,
                "打开服饰币面板。方向键选择，回车确认。写进本地 MetaSave，不跟联机同步。");
            amount = Config.Bind(
                "General",
                "Amount",
                10,
                "每次添加的数量。右下角 HUD 最多显示 65 枚，多出的仍可在抽奖机花。");
            amountText = amount.Value.ToString();
            Logger.LogInfo("AddCosmeticTokens 1.0.1 loaded. Arrow keys select, Enter confirm.");
        }

        private void Update()
        {
            if (promptOpen)
            {
                HandleAmountKeys();
                if (Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    MoveSelect(-1, 0);
                }
                else if (Input.GetKeyDown(KeyCode.RightArrow))
                {
                    MoveSelect(1, 0);
                }
                else if (Input.GetKeyDown(KeyCode.UpArrow))
                {
                    MoveSelect(0, -1);
                }
                else if (Input.GetKeyDown(KeyCode.DownArrow))
                {
                    MoveSelect(0, 1);
                }
                else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                {
                    ConfirmSelect();
                }
                else if (Input.GetKeyDown(KeyCode.Escape))
                {
                    ClosePrompt();
                    return;
                }
            }

            if (!Input.GetKeyDown(openKey.Value))
            {
                return;
            }

            if (promptOpen)
            {
                ClosePrompt();
                return;
            }

            OpenPrompt();
        }

        private void OpenPrompt()
        {
            promptOpen = true;
            selectIndex = 0;
            amountText = amount.Value > 0 ? amount.Value.ToString() : "10";
            statusText = CanEdit(out string reason) ? CountText() : reason;
        }

        private void ClosePrompt()
        {
            promptOpen = false;
            statusText = "";
            releaseGui = true;
        }

        private void OnGUI()
        {
            if (releaseGui)
            {
                GUI.FocusControl(null);
                GUIUtility.hotControl = 0;
                GUIUtility.keyboardControl = 0;
                releaseGui = false;
            }

            if (!promptOpen)
            {
                return;
            }

            EnsureStyles();

            float w = 460f;
            float h = 248f;
            var rect = new Rect((Screen.width - w) * 0.5f, Screen.height * 0.24f, w, h);
            GUI.Box(rect, GUIContent.none, boxStyle);

            GUI.Label(new Rect(rect.x + 18f, rect.y + 12f, w - 36f, 26f), "服饰币", titleStyle);
            GUI.Label(new Rect(rect.x + 18f, rect.y + 42f, w - 36f, 22f), "方向键选择，回车确认，数字改数量，Esc 关闭", labelStyle);

            GUI.Box(new Rect(rect.x + 18f, rect.y + 70f, 160f, 32f), GUIContent.none, amountStyle);
            GUI.Label(new Rect(rect.x + 26f, rect.y + 70f, 144f, 32f), "数量  " + (amountText ?? ""), titleStyle);

            float by = rect.y + 114f;
            float bw = 100f;
            float gap = 8f;
            DrawChoice(new Rect(rect.x + 18f, by, bw, 32f), 0, "绿 普通");
            DrawChoice(new Rect(rect.x + 18f + (bw + gap), by, bw, 32f), 1, "蓝 罕见");
            DrawChoice(new Rect(rect.x + 18f + 2f * (bw + gap), by, bw, 32f), 2, "紫 稀有");
            DrawChoice(new Rect(rect.x + 18f + 3f * (bw + gap), by, bw, 32f), 3, "黄 超稀有");
            DrawChoice(new Rect(rect.x + 18f, by + 42f, 208f, 32f), 4, "四种各加");
            DrawChoice(new Rect(rect.x + 234f, by + 42f, 120f, 32f), 5, "关闭");

            if (!string.IsNullOrEmpty(statusText))
            {
                GUI.Label(new Rect(rect.x + 18f, rect.y + 204f, w - 36f, 28f), statusText, labelStyle);
            }
        }

        private void DrawChoice(Rect rect, int index, string label)
        {
            GUI.Box(rect, GUIContent.none, index == selectIndex ? selectedButtonStyle : buttonStyle);
            GUI.Label(rect, label, index == selectIndex ? selectedButtonStyle : buttonStyle);
        }

        private void MoveSelect(int dx, int dy)
        {
            if (selectIndex <= 3)
            {
                if (dy > 0)
                {
                    selectIndex = selectIndex <= 1 ? 4 : 5;
                    return;
                }

                if (dx == 0)
                {
                    return;
                }

                int x = selectIndex + dx;
                if (x < 0)
                {
                    x = 3;
                }

                if (x > 3)
                {
                    x = 0;
                }

                selectIndex = x;
                return;
            }

            if (dy < 0)
            {
                selectIndex = selectIndex == 4 ? 0 : 3;
                return;
            }

            if (dx != 0)
            {
                selectIndex = selectIndex == 4 ? 5 : 4;
            }
        }

        private void ConfirmSelect()
        {
            switch (selectIndex)
            {
                case 0:
                    TryAdd(SemiFunc.Rarity.Common);
                    break;
                case 1:
                    TryAdd(SemiFunc.Rarity.Uncommon);
                    break;
                case 2:
                    TryAdd(SemiFunc.Rarity.Rare);
                    break;
                case 3:
                    TryAdd(SemiFunc.Rarity.UltraRare);
                    break;
                case 4:
                    TryAddAll();
                    break;
                default:
                    ClosePrompt();
                    break;
            }
        }

        private void HandleAmountKeys()
        {
            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                if (!string.IsNullOrEmpty(amountText))
                {
                    amountText = amountText.Substring(0, amountText.Length - 1);
                }

                return;
            }

            for (int i = 0; i <= 9; i++)
            {
                if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0 + i))
                    || Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad0 + i)))
                {
                    if (amountText == null || amountText.Length >= 4)
                    {
                        amountText = i.ToString();
                    }
                    else
                    {
                        amountText += i.ToString();
                    }

                    amountText = DigitsOnly(amountText);
                    return;
                }
            }
        }

        private void TryAddAll()
        {
            if (!ParseAmount(out int add))
            {
                return;
            }

            if (!TryGetTokens(out List<int> tokens, out string reason))
            {
                statusText = reason;
                return;
            }

            amount.Value = add;
            tokens.AddRange(Repeat((int)SemiFunc.Rarity.Common, add));
            tokens.AddRange(Repeat((int)SemiFunc.Rarity.Uncommon, add));
            tokens.AddRange(Repeat((int)SemiFunc.Rarity.Rare, add));
            tokens.AddRange(Repeat((int)SemiFunc.Rarity.UltraRare, add));
            FinishEdit();
            statusText = "四种各 +" + add + "  " + CountText();
            Logger.LogInfo("AddCosmeticTokens: all +" + add);
        }

        private void TryAdd(SemiFunc.Rarity rarity)
        {
            if (!ParseAmount(out int add))
            {
                return;
            }

            if (!TryGetTokens(out List<int> tokens, out string reason))
            {
                statusText = reason;
                return;
            }

            amount.Value = add;
            tokens.AddRange(Repeat((int)rarity, add));
            FinishEdit();
            statusText = NameOf(rarity) + " +" + add + "  " + CountText();
            Logger.LogInfo("AddCosmeticTokens: " + statusText);
        }

        private bool ParseAmount(out int add)
        {
            add = 0;
            if (Time.unscaledTime < cooldownUntil)
            {
                return false;
            }

            if (!int.TryParse(amountText, out add) || add <= 0)
            {
                statusText = "输入正整数";
                return false;
            }

            if (add > MaxPerClick)
            {
                add = MaxPerClick;
                amountText = MaxPerClick.ToString();
            }

            return true;
        }

        private void FinishEdit()
        {
            if (CosmeticTokenUI.instance != null)
            {
                CosmeticTokenUI.instance.Setup();
            }

            MetaManager.instance.Save();
            cooldownUntil = Time.unscaledTime + 0.4f;
        }

        private bool TryGetTokens(out List<int> tokens, out string reason)
        {
            tokens = null;
            if (!CanEdit(out reason))
            {
                return false;
            }

            tokens = TokensField.GetValue(MetaManager.instance) as List<int>;
            if (tokens == null)
            {
                reason = "代币列表未初始化";
                return false;
            }

            reason = "";
            return true;
        }

        private static bool CanEdit(out string reason)
        {
            if (MetaManager.instance == null || TokensField == null)
            {
                reason = "还没进主菜单";
                return false;
            }

            reason = "";
            return true;
        }

        private static string CountText()
        {
            var tokens = TokensField == null || MetaManager.instance == null
                ? null
                : TokensField.GetValue(MetaManager.instance) as List<int>;
            if (tokens == null)
            {
                return "";
            }

            int c0 = 0, c1 = 0, c2 = 0, c3 = 0;
            for (int i = 0; i < tokens.Count; i++)
            {
                int v = tokens[i];
                if (v == 0) c0++;
                else if (v == 1) c1++;
                else if (v == 2) c2++;
                else if (v == 3) c3++;
            }

            return "绿" + c0 + " 蓝" + c1 + " 紫" + c2 + " 黄" + c3 + " 共" + tokens.Count;
        }

        private static string NameOf(SemiFunc.Rarity rarity)
        {
            switch (rarity)
            {
                case SemiFunc.Rarity.Common: return "绿";
                case SemiFunc.Rarity.Uncommon: return "蓝";
                case SemiFunc.Rarity.Rare: return "紫";
                case SemiFunc.Rarity.UltraRare: return "黄";
                default: return rarity.ToString();
            }
        }

        private static List<int> Repeat(int value, int n)
        {
            var list = new List<int>(n);
            for (int i = 0; i < n; i++)
            {
                list.Add(value);
            }

            return list;
        }

        private static string DigitsOnly(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return "";
            }

            var chars = new char[raw.Length];
            int n = 0;
            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];
                if (c >= '0' && c <= '9')
                {
                    chars[n++] = c;
                }
            }

            return n == 0 ? "" : new string(chars, 0, n);
        }

        private void EnsureStyles()
        {
            if (boxStyle != null)
            {
                return;
            }

            uiFont = Font.CreateDynamicFontFromOSFont(new[]
            {
                "Microsoft YaHei UI",
                "Microsoft YaHei",
                "SimHei"
            }, 16);

            boxStyle = new GUIStyle(GUI.skin.box)
            {
                normal = { background = Tex(new Color(0.08f, 0.09f, 0.11f, 0.92f)) }
            };
            titleStyle = Style(18, FontStyle.Bold, Color.white);
            labelStyle = Style(14, FontStyle.Normal, new Color(0.85f, 0.86f, 0.88f));
            amountStyle = new GUIStyle(GUI.skin.box)
            {
                font = uiFont,
                fontSize = 18,
                alignment = TextAnchor.MiddleLeft,
                normal =
                {
                    textColor = Color.white,
                    background = Tex(new Color(0.16f, 0.17f, 0.2f, 0.95f))
                }
            };
            buttonStyle = new GUIStyle(GUI.skin.box)
            {
                font = uiFont,
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal =
                {
                    textColor = new Color(0.85f, 0.86f, 0.88f),
                    background = Tex(new Color(0.18f, 0.19f, 0.22f, 0.95f))
                }
            };
            selectedButtonStyle = new GUIStyle(buttonStyle)
            {
                normal =
                {
                    textColor = Color.white,
                    background = Tex(new Color(0.78f, 0.55f, 0.12f, 0.95f))
                }
            };
        }

        private GUIStyle Style(int size, FontStyle weight, Color color)
        {
            return new GUIStyle(GUI.skin.label)
            {
                font = uiFont,
                fontSize = size,
                fontStyle = weight,
                alignment = TextAnchor.MiddleLeft,
                normal = { textColor = color }
            };
        }

        private static Texture2D Tex(Color color)
        {
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, color);
            tex.Apply();
            return tex;
        }
    }
}
