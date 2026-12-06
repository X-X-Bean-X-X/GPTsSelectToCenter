/*!
 * Cities: Skylines II UI Module
 * Id: GPTSelectToCenterToolbar
 * Author: X_Bean_X
 * Version: 1.420.10
 * Dependencies:
 */
const { createElement: h, useEffect, useRef, useState } = window.React;
const { Button, Tooltip } = window["cs2/ui"];
const { bindValue, useValue, trigger } = window["cs2/api"];

const id = "GPTSelectToCenterToolbar";
const title = "GPT's Select to Center";
const rows = [
    { key: "enabled", label: "Enabled", value: bindValue(id, "enabled", false) },
    { key: "requireHotkey", label: "Require hotkey to center", value: bindValue(id, "requireHotkey", false) },
    { key: "keepFocus", label: "Keep selected object in focus", value: bindValue(id, "keepFocus", false) },
];
const selectionHotkey = bindValue(id, "selectionHotkey", "");

const styles = {
    anchor: { position: "relative", display: "flex", flexShrink: 0 },
    icon: { width: "100%", height: "100%", display: "block", objectFit: "cover", pointerEvents: "none" },
    panel: {
        position: "absolute", top: "100%", left: 0, marginTop: "6rem", zIndex: 20,
        width: "270rem", maxWidth: "75vw", padding: "9rem", borderRadius: "8rem",
        border: "1rem solid #406376", backgroundColor: "#182a37", color: "#eef7fb",
        boxShadow: "0 4rem 14rem #000a", pointerEvents: "auto"
    },
    title: { fontSize: "16rem", fontWeight: 700, padding: "3rem 6rem 8rem" },
    row: {
        width: "100%", display: "flex", alignItems: "center", justifyContent: "space-between",
        minHeight: "31rem", padding: "5rem 6rem", marginTop: "2rem", borderRadius: "4rem",
        border: "1rem solid #3b5666", backgroundColor: "#213745", color: "#eef7fb",
        fontSize: "13rem", textAlign: "left", cursor: "pointer"
    },
    state: { fontWeight: 700, marginLeft: "8rem", flexShrink: 0 },
    off: { color: "#b8c9d3" },
    on: { color: "#63edff" }
};

function SettingToggle({ row }) {
    const enabled = useValue(row.value);
    return h("button", {
        type: "button", role: "switch", "aria-checked": enabled, "aria-label": row.label,
        style: styles.row, onClick: () => trigger(id, row.key + "Changed", !enabled)
    }, h("span", null, row.label),
        h("span", { style: { ...styles.state, ...(enabled ? styles.on : styles.off) } }, enabled ? "On" : "Off"));
}

function HotkeyControls({ close }) {
    const hotkey = useValue(selectionHotkey);
    return h(window.React.Fragment, null,
        h("button", {
            type: "button", style: { ...styles.row, flexDirection: "column", alignItems: "flex-start" },
            "aria-label": "Change arm next selection hotkey",
            onClick: () => { close(); trigger(id, "editHotkey"); }
        }, h("span", null, "Arm next selection hotkey"),
            h("span", { style: { ...styles.on, fontWeight: 700, marginTop: "3rem", whiteSpace: "normal" } }, hotkey || "Edit")),
        h("button", {
            type: "button", style: styles.row, onClick: () => trigger(id, "resetBindings")
        }, "Reset key bindings"));
}

function Toolbar() {
    const [open, setOpen] = useState(false);
    const anchor = useRef(null);
    const nativeButton = useRef(null);

    useEffect(() => {
        if (!open) return;

        function closeOnOutsideClick(event) {
            if (anchor.current && !anchor.current.contains(event.target)) setOpen(false);
        }

        function closeOnEscape(event) {
            if (event.key !== "Escape" && event.key !== "Esc") return;
            event.preventDefault();
            event.stopPropagation();
            setOpen(false);
            nativeButton.current?.querySelector("button")?.focus();
        }

        document.addEventListener("mousedown", closeOnOutsideClick, true);
        document.addEventListener("keydown", closeOnEscape, true);
        return () => {
            document.removeEventListener("mousedown", closeOnOutsideClick, true);
            document.removeEventListener("keydown", closeOnEscape, true);
        };
    }, [open]);

    return h("div", { ref: anchor, style: styles.anchor },
        h("div", { ref: nativeButton },
            h(Tooltip, { tooltip: title },
                h(Button, {
                    variant: "floating", style: { padding: 0, backgroundColor: "transparent", overflow: "hidden" },
                    "aria-label": title, "aria-expanded": open, "aria-haspopup": "dialog",
                    "aria-controls": id + "Menu", tooltipLabel: title,
                    onSelect: () => setOpen(value => !value)
                }, h("img", { src: "coui://ui-mods/GPTSelectToCenterToolbar.png", alt: "", draggable: false, style: styles.icon })))),
        open ? h("div", { id: id + "Menu", role: "dialog", "aria-label": title, style: styles.panel },
            h("div", { style: styles.title }, title),
            rows.map(row => h(SettingToggle, { key: row.key, row })),
            h(HotkeyControls, { close: () => setOpen(false) })) : null);
}

export const hasCSS = false;

export default function register(registry) {
    registry.append("GameTopLeft", Toolbar);
}
