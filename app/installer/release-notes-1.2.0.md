### What's new in 1.2.0
- **Balance replies work again.** On some setups the modem's message store stopped responding, so the operator's reply
  to *Check balance* never reached the app (Windows' "Operator messages" app still showed it). Incoming SMS now arrive
  through the Windows SMS router, the same path that app uses: the balance updates about a second after the reply arrives,
  and multipart messages come in already joined.
- **Mobile data Connect / Disconnect** on the Overview carrier card. Disconnecting only stops data: the SIM stays
  registered, so SMS and balance checks keep working.
- CLI: `cellular data on|off`.

### Also included (1.1.0, not released separately)
- Carrier profiles for **Hutch, Dialog and SLTMobitel**, with the current MCC/MNC mapping (ex-Airtel → Dialog, ex-Etisalat → Hutch).
- **Device → Carrier & balance:** set the balance SMS number and keyword, accepted reply senders, and a carrier logo per operator.
  Only Hutch's method (`BAL` to 344) is built in and verified; Dialog and SLTMobitel don't publish an SMS balance method, so you enter theirs.
- The balance-reply reader understands more credit, expiry and data phrasings and date formats.
- A saved balance is tied to the SIM it came from; inserting a different SIM clears it.

### Known limitations
- Neighbouring cells can't be shown and a particular cell can't be chosen: the DW5820e driver doesn't report them and
  Windows has no cell-selection interface.
- USSD still doesn't work on LTE with this modem (blocked by default).

### Install
Run `CellularStudio-1.2.0-x64.msi`. It's a per-user install (no admin, no separate .NET) and upgrades earlier versions
in place, keeping your settings and messages. The installer and app are signed with the self-signed certificate described
in the [1.0.1 release](https://github.com/surin721/CellularStudio/releases/tag/v1.0.1) (thumbprint
`0FA0531163DABC4B48E009C2F266C9004864C526`); `CellularStudio-codesign.cer` is attached below.
