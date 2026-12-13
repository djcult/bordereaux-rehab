Feature: Policy identity inference

  Scenario: Suggest a shared policy identity
    Given the following source facts
      | Id | PolicyRef | Insured      | Inception  |
      | F1 | POL-00123 | Acme Limited | 2026-01-01 |
    And the following target facts
      | Id | PolicyRef | Insured  | Inception  |
      | F2 | 00123     | ACME Ltd | 2026-01-01 |
    And the mock capability is configured to return
      | Id | Predicate    | Subject | Object | Evidence | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | F1,F2    | Controlled hypothesis |
    When the mock policy identity capability is invoked
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   | Origin               | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | Proposed | mock-policy-identity | Controlled hypothesis |
    And the suggestion evidence should be
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
    And the accepted inferences should be empty
    And the original facts should remain unchanged

  Scenario: No suggestion from a source-only context
    Given the following source facts
      | Id | PolicyRef |
      | F1 | POL-00123 |
    When the mock policy identity capability is invoked
    Then the inference suggestions should be empty
    And the accepted inferences should be empty
    And the context target facts should be empty
    And the original facts should remain unchanged

  Scenario: The same fact can belong to both roles
    Given the following source facts
      | Id | PolicyRef |
      | F1 | POL-00123 |
    And the following target facts
      | Id | PolicyRef |
      | F1 | POL-00123 |
    When the mock policy identity capability is invoked
    Then the context source facts should be
      | Id | PolicyRef |
      | F1 | POL-00123 |
    And the context target facts should be
      | Id | PolicyRef |
      | F1 | POL-00123 |
    And the inference suggestions should be empty
    And the original facts should remain unchanged
