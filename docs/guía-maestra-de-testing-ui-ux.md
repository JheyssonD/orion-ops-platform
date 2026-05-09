# Guía Maestra de Testing UI/UX: Validaciones Críticas con Playwright

Esta guía establece los estándares mínimos de validación para garantizar una interfaz robusta, accesible y libre de errores de interacción (como clics desviados o saltos de layout).

---

## 1. Diseño, Estilos y Consistencia (UI)
El objetivo es asegurar que la implementación sea fiel al Design System y visualmente estable.

- [ ] **Regresión Visual:** Uso de `toHaveScreenshot()` en componentes críticos (Botones, Headers, Cards).
- [ ] **Design Tokens:** Validar que `color`, `font-family` y `font-size` coincidan con la paleta oficial vía `getComputedStyle`.
- [ ] **Temas (Dark/Light):** Verificación de contraste y persistencia de tema tras recarga de página.
- [ ] **Imágenes y Media:** 
    - Uso de `aspect-ratio` para evitar colapsos.
    - Validación de `alt text` y placeholders (Skeletons) durante la carga.

---

## 2. Experiencia de Usuario y Estabilidad (UX)
Prevenir la frustración del usuario por comportamientos inesperados del layout.

- [ ] **Layout Stability (CLS):** Validar que el `boundingBox` de los elementos no cambie bruscamente durante la carga de assets.
- [ ] **Puntería y Hitboxes:** 
    - Área mínima de interacción de **44x44px**.
    - Distancia mínima (Gap) de **8px-16px** entre elementos de acción opuesta (ej. Select vs Cancelar).
- [ ] **Feedback de Interacción:** 
    - Los botones deben mostrar estado `loading` o `disabled` tras el primer clic.
    - Los Spinners no deben "parpadear" en conexiones ultra rápidas (delay de 200ms).
- [ ] **Manejo de Errores:** 
    - Notificaciones (Toasts) con tiempo de lectura proporcional (1s por cada 120 palabras).
    - Asociación de errores inline mediante `aria-describedby`.

---

## 3. Funcionalidad por Componente
Validaciones específicas para evitar fallos de lógica visual.

- [ ] **Modales:** Implementar **Focus Trap** (el foco no sale del modal con Tab) y cierre con `Esc`.
- [ ] **Navbars/Menú:** El menú hamburguesa debe bloquear el scroll del `body` al estar abierto.
- [ ] **Tablas Complejas:** Validar `sticky headers` y que el contenido no se desborde de las celdas (ellipsis).
- [ ] **Drag & Drop:** Cambios visuales en la "Drop Zone" al hacer hover con un elemento arrastrable.
- [ ] **Selects/Dropdowns:** Validar que el clic expanda el menú y cambie el atributo `aria-expanded="true"`.

---

## 4. Accesibilidad (A11y)
Garantizar que la aplicación sea usable por todos.

- [ ] **Navegación por Teclado:** Todo elemento interactivo debe tener un indicador de `focus` visible.
- [ ] **Escaneo Automático:** Integración de `@axe-core/playwright` para detectar fallos de contraste y jerarquía de headers.
- [ ] **Semántica:** Uso correcto de roles ARIA y labels en elementos sin texto visual.

---

## 5. Responsividad
- [ ] **Viewports:** Pruebas consistentes en Mobile (375px), Tablet (768px) y Desktop (1920px).
- [ ] **Adaptabilidad:** Validar que no exista scroll horizontal inesperado en dispositivos móviles.

---

## 6. Estándares Industriales y Avanzados (Nivel Senior)
Validaciones adicionales para entornos críticos y alta usabilidad.

- [ ] **Resiliencia de Red:** Probar la interfaz con **Throttling (Slow 3G)**. Los Skeletons deben ser visibles y los reintentos automáticos no deben bloquear la UI.
- [ ] **Contraste Industrial (AAA):** Verificar que los textos críticos cumplan con el ratio **7:1** (WCAG AAA) para legibilidad en condiciones de luz extrema.
- [ ] **Anunciadores en Vivo:** Uso de `aria-live` para que los lectores de pantalla notifiquen actualizaciones dinámicas (mensajes de SignalR o Toasts) sin interrumpir el flujo.
- [ ] **Persistencia de Estado:** Validar que filtros, búsquedas y posición de scroll se mantengan tras navegar "atrás y adelante".
- [ ] **Hitbox Industrial:** Para acciones críticas (Ej: Suspender), el área de interacción debe ser de **48x48px** (apto para uso con guantes/entornos táctiles).
- [ ] **Empty States:** Toda lista vacía debe mostrar una ilustración/mensaje descriptivo y un botón de acción principal.
- [ ] **Performance Budgets:** 
    - LCP (Largest Contentful Paint) < 2.5s.
    - TBT (Total Blocking Time) < 300ms.

---

## Snippet de Validación de Estabilidad (Prevención de Clic Fallido)

```javascript
/**
 * Valida que un elemento sea estable antes de interactuar para evitar
 * clics en coordenadas erróneas por saltos de layout.
 */
async function clickConEstabilidad(page, selector) {
  const element = page.locator(selector);
  const boxBefore = await element.boundingBox();
  
  await element.hover();
  await page.waitForTimeout(100); // Margen para detectar micro-movimientos
  
  const boxAfter = await element.boundingBox();
  
  if (boxBefore.y !== boxAfter.y || boxBefore.x !== boxAfter.x) {
    throw new Error(`Layout Inestable: El elemento ${selector} se movió.`);
  }
  
  await element.click();
}