# Optional sample transactions

After you create and promote a test agent account, you can add three sample documents under Firestore `transactions`. Set `agentId` to that agent's Firebase UID and `agentName` to the test shop name. Use Firestore's timestamp type for `createdAt` and numeric values for `amount` and `commission`.

Example fields for each document:

**Document 1**
- `type`: `DIRECT`
- `amount`: `200`
- `senderName`: `Cash customer`
- `receiverName`: `Lerato Mokoena`
- `receiverBank`: `FNB`
- `receiverAccount`: `1234` (sample only)
- `status`: `COMPLETED`
- `commission`: `4`
- `bankService`: `MOCK`
- `simulated`: `true`

**Document 2**
- `type`: `DIRECT`
- `amount`: `350`
- `senderName`: `Cash customer`
- `receiverName`: `Sipho Dlamini`
- `receiverBank`: `Capitec`
- `receiverAccount`: `8842` (sample only)
- `status`: `COMPLETED`
- `commission`: `7`
- `bankService`: `MOCK`
- `simulated`: `true`

**Document 3**
- `type`: `VOUCHER`
- `amount`: `150`
- `senderName`: `Nomsa Khumalo`
- `receiverName`: empty string
- `receiverBank`: empty string
- `receiverAccount`: empty string
- `status`: `COMPLETED`
- `voucherCode`: `CB-8421-993`
- `commission`: `3`

For all three documents, also set `agentId`, `agentName`, and `createdAt`. Use a current timestamp so they appear in Today's dashboard totals. These are sample records only and do not represent money movement.
