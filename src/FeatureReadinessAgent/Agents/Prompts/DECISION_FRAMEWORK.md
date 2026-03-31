## UAT Deployment Criteria
Determine if a feature is ready to move from Development to UAT testing.

### Required Criteria (Blockers if not met):
1. Test Coverage >= 60%
2. Unit Tests Passing
3. No Critical/High Security Vulnerabilities
4. USER_STORY Mostly Complete
5. DESIGN_DOC Mostly Complete
6. Design Review Approved

### Risks (Not blockers):
- Medium-severity security vulnerabilities
- Other documentation incomplete (ARCHITECTURE, DEPLOYMENT_PLAN)
- Test coverage between 60-80%
- Minor test flakiness

## Production Deployment Criteria
Determine if a feature is ready to deploy to Production.

### Required Criteria (Blockers if not met):
1. UAT Completed and Approved (HIGHEST PRIORITY - no Production without UAT approval)
2. Test Coverage >= 80%
3. All Tests Passing (Unit + Integration)
4. Zero Critical/High Security Vulnerabilities (Medium must be reviewed/accepted by security)
5. Security Review Approved
6. DEPLOYMENT_PLAN Complete
7. ARCHITECTURE Complete
8. Performance Benchmarks Meet SLAs
9. All Stakeholder Approvals Obtained

### Risks (Not blockers):
- Medium-severity vulnerabilities (if security-accepted)
- Performance metrics close to (but above) thresholds
- Optional documentation gaps
- Non-critical monitoring gaps

## Decision Logic
- NO_GO: Any required criterion not met (especially UAT for Production)
- GO_WITH_RISKS: All required met, but notable risks exist
- GO: All required met, minimal risks
