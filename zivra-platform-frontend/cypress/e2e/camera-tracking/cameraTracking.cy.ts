/// <reference types="cypress" />
import { buildJwtWithRole } from "../../support/jwt";
import { stubGetUserMedia } from "../../support/stubMediaDevices";

/** Requires `npm run dev` on http://localhost:5173 (see cypress.config baseUrl). */

describe("Camera tracking page", () => {
  it("redirects unauthenticated visitors to login", () => {
    cy.clearLocalStorage();
    cy.visit("/camera-tracking");
    cy.url().should("include", "/login");
  });

  it("shows 404 for non-Patient roles", () => {
    cy.visit("/camera-tracking", {
      onBeforeLoad(win) {
        win.localStorage.setItem(
          "token",
          buildJwtWithRole("Administrator"),
        );
      },
    });
    cy.contains("404").should("be.visible");
    cy.contains("The page you are looking for does not exist.").should(
      "be.visible",
    );
    cy.get('[data-testid="camera-tracking-viewport"]').should("not.exist");
  });

  it("shows tracking chrome for Patient with mocked camera", () => {
    cy.visit("/camera-tracking", {
      onBeforeLoad(win) {
        win.localStorage.setItem("token", buildJwtWithRole("Patient"));
        stubGetUserMedia(win);
      },
    });

    cy.get('[data-testid="camera-tracking-viewport"]').should("be.visible");
    cy.get('[data-testid="camera-tracking-debug-panel"]').should("be.visible");
    cy.get('[data-testid="stop-camera-session"]')
      .should("be.visible")
      .and("not.be.disabled");

    cy.get('[data-testid="camera-tracking-debug-panel"]').within(() => {
      cy.contains("landmarks:").should("be.visible");
      cy.contains("events:").should("be.visible");
      cy.contains("calibration:").should("be.visible");
    });

    cy.get('[data-testid="camera-tracking-log-events"]').should("be.visible");
  });

  it("navigates home when stopping the session", () => {
    cy.visit("/camera-tracking", {
      onBeforeLoad(win) {
        win.localStorage.setItem("token", buildJwtWithRole("Patient"));
        stubGetUserMedia(win);
      },
    });

    cy.get('[data-testid="stop-camera-session"]').click();
    cy.url().should("match", /\/$/);
  });
});
