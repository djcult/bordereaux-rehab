Feature: Inference suggestion lifecycle

  Background:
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

  Scenario Outline: Review a suggestion
    When the following decisions are applied
      | Suggestion | Decision   | Evaluator | Rationale |
      | S1         | <Decision> | Reviewer  | Reviewed  |
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   | Origin               | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | <Status> | mock-policy-identity | Controlled hypothesis |
    And the recorded decisions should be
      | Suggestion | Decision   | Evaluator | Rationale |
      | S1         | <Decision> | Reviewer  | Reviewed  |
    And the suggestion evidence should be
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
    And the original facts should remain unchanged

    Examples:
      | Decision | Status   |
      | Accept   | Accepted |
      | Reject   | Rejected |

  Scenario: Acceptance exposes the original suggestion as accepted knowledge
    When the following decisions are applied
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Accept   | Reviewer  | Reviewed  |
    Then the accepted inferences should be
      | Id | Predicate    | Subject | Object | Status   |
      | S1 | SamePolicyAs | F1      | F2     | Accepted |

  Scenario: Rejection exposes no accepted inference
    When the following decisions are applied
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Reject   | Reviewer  | Reviewed  |
    Then the accepted inferences should be empty
