# Pix lab HTTP contracts

Open the `bruno/` collection in Bruno, select the **Local** environment and run it in order. Requests exercise the PSP's public boundary and the external contracts of the fictional participant and directory. The local environment points to the PSP at `localhost:5100` and the participant at `localhost:5101`.

Initiation uses one cent from the synthetic `account-b` account and the same idempotency key on each run. Returned IDs are passed to repeat and query requests. The payment used in direct participant tests has an identity unique to the collection. The collection can be rerun on the same installation.

In CI, from `contracts/bruno`, run `bru run --env Local --reporter-junit /path/contracts.xml`. The xUnit suite covers concurrency, post-commit failures and effects on balances. Infrastructure setup and configuration are in the repository README.

For voluntary returns, `X-Client-Id` identifies the technical client and `X-Receiver-Account` declares the original receiving account only in the simulation. The collection covers partial return, repetition of the same operation, cumulative amount above settlement and an attempt by another account holder. The original settlement retains its identity.

## Asynchronous delivery

The `pix.liquidacoes` envelope contract is in [pix-settlement.v1.schema.json](events/pix-settlement.v1.schema.json). `eventId` identifies a logical publication and must survive redelivery. `paymentId` identifies the PSP instruction. The worker retrieves the amount, destination and external operation identity from storage. An unknown higher version should go to the dead-letter queue. Fixtures in [events/fixtures](events/fixtures) represent a historical version, an optional field and a breaking version change.
