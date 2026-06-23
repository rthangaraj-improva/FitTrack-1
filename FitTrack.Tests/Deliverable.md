# Testing Deliverable

### (a) What does `Times.Never` verify and why is verifying behavior sometimes the more important assertion?
`Times.Never` verifies that a mock dependency was **not** invoked during the test's execution. Verifying behavior (how a class interacts with its dependencies) is often more important than just checking return values because it ensures that side effects (like saving to a database, publishing events to a message broker, or calling an external API) happen only when they are supposed to. If we merely assert that an exception is thrown on a failed booking, but forget to verify the behavior, a bug could slip through where the booking is incorrectly saved to the database *before* the exception is thrown.

### (b) What would you look at first if your coverage report showed `BookingService` at 40%?
If code coverage was low (e.g., 40%), I would first look at the coverage report (like the Cobertura HTML or XML output) to identify the specific lines and branches that are highlighted in red (uncovered). These unexecuted branches usually represent edge cases—such as exception handling paths, alternate `if/else` conditions, or null checks that were not triggered by the existing test suite. I would then write additional tests targeting those uncovered scenarios.

### (c) Who or what would consume the `.trx` file you generated, and what would they do with it?
A `.trx` file is a structured XML file containing test execution results. It is primarily consumed by Continuous Integration/Continuous Deployment (CI/CD) systems, such as GitHub Actions, Azure DevOps, or Jenkins. These platforms parse the `.trx` file to display test results in pull request summaries, track historical test pass/fail rates over time, automatically fail builds when tests regress, and feed data into developer dashboards.
