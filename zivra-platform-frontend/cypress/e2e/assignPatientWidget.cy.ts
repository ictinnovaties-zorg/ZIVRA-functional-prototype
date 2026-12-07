import * as credentials from '../fixtures/credentials.json';

describe('template spec', () => {

  beforeEach(() => {
    cy.visit('http://localhost:5173/login');
    cy.get('input[type="email"]').type(credentials.valid_therapist.email);
    cy.get('input[type="password"]').type(credentials.valid_therapist.password);
    cy.get('button[type="submit"]').click();
    cy.url({ timeout: 10000 }).should('eq', 'http://localhost:5173/');
  });

  it('should show a notification that you need to enter a patients email', () => {
    cy.contains('button', 'Assign Patient').click()
    cy.contains('Email required').should('be.visible')
  })

  it('should show a notification that you need to enter a valid email', () => {
    cy.get('input[name="patientEmail"]').type('test@')
    cy.contains('button', 'Assign Patient').click()
    cy.contains('Invalid email').should('be.visible')
  })

  it('should show a notification that the patient with the entered email could not be found', () => {
    cy.get('input[name="patientEmail"]').type('test@test.com')
    cy.contains('button', 'Assign Patient').click()
    cy.contains('Patient not found').should('be.visible')

  })

  it('should show a notification that the patient with the entered email is already assigned to a therapist', () => {
    cy.get('input[name="patientEmail"]').type('ninalune@yes.com')
    cy.contains('button', 'Assign Patient').click()
    cy.contains('Patient already assigned to a therapist').should('be.visible')
  })
})