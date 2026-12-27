# 0001. Keep evidence processing local

**Accepted design.** Recorded 2026-12-27 from the existing [architecture](../ARCHITECTURE.md) and [project scope](../PROJECT.md). Implementation is partial.

## Context

A consultant may have confidential lab reports and intermittent connectivity. Only the consultant can decide which evidence may leave the computer.

## Decision

Run the Windows application and Python reader locally. Keep source files in place. Use a local database outside synced folders for future project records. Any future AI handoff starts with an explicit, reviewable local export. The user controls subsequent sharing.

## Alternatives and consequences

A hosted document service would introduce network dependence and an additional copy of the evidence. Direct cloud integrations would require accounts and a separate permissions model. Local processing puts backup and recovery on the workstation. A synced source folder can still transfer files through its own provider.

## Verification

Check **OFF-01**, **PRIV-01** and **OUT-01** in the [requirements](../REQUIREMENTS.md). The current shell uses fictional documents and a local settings file. Database storage, worker integration and reviewed export remain future work.
