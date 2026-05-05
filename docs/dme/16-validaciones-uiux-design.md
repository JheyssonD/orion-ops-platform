Esta es la **Guía Maestra de Validaciones Esenciales** para asegurar que tu aplicación no solo funcione, sino que sea profesional, precisa y resiliente. Está diseñada para evitar errores de "puntería" y garantizar una experiencia de usuario (UX) impecable mediante Playwright.

---

## 1. Diseño y Estética (Visual Testing)
El objetivo es que la interfaz sea fiel al diseño original y que no existan cambios inesperados en el CSS.

*   **Regresión Visual:** Realizar *screenshots* de componentes clave (botones, headers, cards) y compararlos con una base de referencia (`expect(page).toHaveScreenshot()`).
*   **Consistencia de Marca:** Validar que los colores (`background-color`), fuentes (`font-family`) y tamaños de texto sean consistentes con los *design tokens*.
*   **Estados de Hover/Active:** Verificar que los cambios de estilo al pasar el mouse sean inmediatos y usen los colores correctos.
*   **Iconografía:** Asegurar que los iconos carguen correctamente y no se vean como "cuadros vacíos" si falla la fuente de iconos.

## 2. Interfaz de Usuario (UI) y Funcionalidad
Aquí validamos que los componentes respondan a las acciones del usuario de forma atómica y robusta.

*   **Áreas de Clic (Hitboxes):** Validar que el área interactiva sea suficiente (mínimo 44x44px en móviles) y que no haya solapamiento entre elementos (ej. que un botón de "Cancelar" no esté pegado a un "Select").
*   **Flujos de Formulario:** 
    *   Validación en tiempo real (inline errors).
    *   Bloqueo de botón *Submit* tras el primer clic para evitar duplicados.
    *   Máscaras de entrada (teléfonos, fechas) funcionando correctamente.
*   **Navegación y Modales:**
    *   **Focus Trap:** Al abrir un modal, el foco del teclado debe quedarse dentro de él.
    *   **Cierre de Elementos:** Validar que `Esc` cierre menús, modales y tooltips.
*   **Tablas y Listas:** Probar el ordenamiento, filtrado y que el *scroll* (especialmente el horizontal) no rompa la cabecera.



## 3. Experiencia de Usuario (UX)
Validamos la fluidez, la retroalimentación y la estabilidad del diseño.

*   **Estabilidad del Layout (CLS):** Asegurar que al cargar imágenes o banners, el contenido de abajo no "salte" bruscamente.
*   **Feedback de Carga:** Si una acción tarda más de 300ms, debe aparecer un indicador de carga (spinner o skeleton) que bloquee la interacción errónea.
*   **Persistencia de Estados:** Si el usuario filtra una tabla y refresca la página, los filtros deben persistir (si así lo dicta el negocio).
*   **Manejo de Errores:** Validar que ante un fallo de red o API, aparezca un mensaje de error claro con una acción de "Reintentar", no una pantalla en blanco.

## 4. Accesibilidad (A11y)
Un diseño que no es accesible no es un buen diseño.

*   **Navegación por Teclado:** Validar que se puede recorrer toda la app solo con la tecla `Tab` y que el indicador de foco sea siempre visible.
*   **Contraste de Color:** Usar `@axe-core/playwright` para asegurar que el texto sea legible contra su fondo según WCAG.
*   **Etiquetado Semántico:** Verificar que las imágenes tengan `alt`, los botones tengan `aria-label` (si no tienen texto) y los inputs estén ligados a sus `labels`.
*   **Anuncios de Estado:** Los mensajes de éxito o error deben estar en regiones `aria-live` para que los lectores de pantalla los anuncien.

## 5. Responsividad (Multi-dispositivo)
El diseño debe adaptarse, no solo encogerse.

*   **Viewports Críticos:** Testear en Desktop (1920x1080), Tablet (768x1024) y Mobile (375x667).
*   **Menú Hamburguesa:** Validar que aparezca en móviles y desaparezca en desktop, y que al abrirlo no permita el *scroll* del contenido de fondo.
*   **Imágenes Adaptativas:** Verificar que se carguen versiones más ligeras de las imágenes en dispositivos móviles si se usa `srcset`.
*   **Orientación:** Validar que el diseño no se rompa al pasar de Portrait a Landscape.



## 6. Consistencia y Temas
*   **Modo Oscuro/Claro:** Validar que todos los componentes cambien de color correctamente y que el contraste se mantenga en ambos modos.
*   **Sincronización de Datos:** Si cambias algo en un modal, la vista principal detrás debe actualizarse sin necesidad de recargar manualmente.
*   **Multi-pestaña:** Validar el comportamiento si el usuario tiene la aplicación abierta en dos pestañas del navegador (manejo de sesiones y almacenamiento local).

---

### Resumen de Ejecución Técnica en Playwright

| Categoría | Herramienta/Método | Prioridad |
| :--- | :--- | :--- |
| **Visual** | `expect(page).toHaveScreenshot()` | Alta |
| **Funcional** | Page Object Model (POM) + Acciones | Crítica |
| **Accesibilidad** | `@axe-core/playwright` | Alta |
| **Estabilidad** | `boundingBox()` + Checks de proximidad | Media |
| **Layout** | `page.setViewportSize()` | Crítica |
| **Garantía UI** | `isSubmitting` + `disabled` states | Crítica |

---

## 7. Blindaje Industrial Staff (Addendum)
Estas validaciones son mandatorias para asegurar la resiliencia en entornos de alta criticidad operativa.

*   **Submit Lock (Garantía de Unicidad):** Todo botón de acción asíncrona debe bloquearse tras el primer clic y mostrar un estado de "Procesando" (spinner). Esto evita duplicidad de datos por latencia o ansiedad del usuario.
*   **Focus Trap (Confinamiento de Foco):** Al abrir un modal, el foco del teclado debe quedar confinado dentro del mismo. El usuario no debe poder "tabular" hacia elementos fuera del modal.
*   **Scroll Lock (Inmovilización de Fondo):** Al activar capas superiores (modales, drawers), se debe inhabilitar el scroll del body (`overflow: hidden`) para evitar la pérdida del contexto visual.
*   **Empty States (Diagnóstico Visual):** Prohibido dejar contenedores vacíos sin feedback. Se debe mostrar un mensaje de "No hay datos disponibles" con una acción sugerida.
*   **Z-Index Hierarchy:** Los Toasts deben tener el nivel máximo (`z-100`), seguidos de los Modales (`z-50`) y el Header (`z-30`).

---

**Recomendación Pro:** Envuelve estas pruebas en un flujo de **Integración Continua (CI)**. Playwright permite ejecutar estos tests en paralelo, lo que te garantiza que cada *commit* mantenga la integridad visual y funcional sin retrasar el desarrollo.