Feature: Inference suggestion lifecycle

  Scenario: Accept an inference suggestion
    Given the following source facts
      | Id | PolicyRef |
      | F1 | POL-00123 |
    And the following target facts
      | Id | PolicyRef |
      | F2 | 00123     |
    And the mock capability is configured to return
      | Id | Predicate    | Subject | Object | Evidence | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | F1,F2    | Controlled hypothesis |
    And the mock policy identity capability is invoked
    When the following decisions are applied
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Accept   | Reviewer  | Reviewed  |
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   | Origin               | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | Accepted | mock-policy-identity | Controlled hypothesis |
    And the recorded decisions should be
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Accept   | Reviewer  | Reviewed  |
    And the suggestion evidence should be
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
    And the accepted inferences should be
      | Id | Predicate    | Subject | Object | Status   |
      | S1 | SamePolicyAs | F1      | F2     | Accepted |
    And the original facts should remain unchanged

  Scenario: Reject an inference suggestion
    Given the following source facts
      | Id | PolicyRef |
      | F1 | POL-00123 |
    And the following target facts
      | Id | PolicyRef |
      | F2 | 00123     |
    And the mock capability is configured to return
      | Id | Predicate    | Subject | Object | Evidence | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | F1,F2    | Controlled hypothesis |
    And the mock policy identity capability is invoked
    When the following decisions are applied
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Reject   | Reviewer  | Reviewed  |
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   | Origin               | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | Rejected | mock-policy-identity | Controlled hypothesis |
    And the recorded decisions should be
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Reject   | Reviewer  | Reviewed  |
    And the suggestion evidence should be
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
    And the accepted inferences should be empty
    And the original facts should remain unchanged

  Scenario: Evaluate competing suggestions independently
    Given the following source facts
      | Id | PolicyRef | Insured  |
      | F1 | POL-123   | Acme Ltd |
    And the following target facts
      | Id | PolicyRef | Insured      |
      | F2 | 123       | Acme Limited |
      | F3 | 123-A     | Acme Limited |
    And the mock capability is configured to return
      | Id | Predicate    | Subject | Object | Evidence | Rationale        |
      | S1 | SamePolicyAs | F1      | F2     | F1,F2    | First hypothesis |
      | S2 | SamePolicyAs | F1      | F3     | F1,F3    | Other hypothesis |
    And the mock policy identity capability is invoked
    When the following decisions are applied
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Accept   | Reviewer  | Confirmed |
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   | Origin               | Rationale        |
      | S1 | SamePolicyAs | F1      | F2     | Accepted | mock-policy-identity | First hypothesis |
      | S2 | SamePolicyAs | F1      | F3     | Proposed | mock-policy-identity | Other hypothesis |
    And the recorded decisions should be
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Accept   | Reviewer  | Confirmed |
    And the accepted inferences should be
      | Id | Predicate    | Subject | Object | Status   |
      | S1 | SamePolicyAs | F1      | F2     | Accepted |
    And the suggestion evidence should be
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
      | S2         | F1   |
      | S2         | F3   |
    And the original facts should remain unchanged

  Scenario: Preserve conflicting reported premiums after accepting identity
    Given the following source facts
      | Id | PolicyRef | Premium |
      | F1 | POL-123   | 1000    |
    And the following target facts
      | Id | PolicyRef | Premium |
      | F2 | POL-123   | 1200    |
    And the mock capability is configured to return
      | Id | Predicate    | Subject | Object | Evidence | Rationale        |
      | S1 | SamePolicyAs | F1      | F2     | F1,F2    | Shared reference |
    And the mock policy identity capability is invoked
    When the following decisions are applied
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Accept   | Reviewer  | Confirmed |
    Then the accepted inferences should be
      | Id | Predicate    | Subject | Object | Status   |
      | S1 | SamePolicyAs | F1      | F2     | Accepted |
    And the context source facts should be
      | Id | PolicyRef | Premium |
      | F1 | POL-123   | 1000    |
    And the context target facts should be
      | Id | PolicyRef | Premium |
      | F2 | POL-123   | 1200    |
    And the original facts should remain unchanged
