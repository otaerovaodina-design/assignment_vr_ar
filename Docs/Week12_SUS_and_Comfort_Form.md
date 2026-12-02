# Playtest questionnaire — Group Odina

Tester code: ________ Date: ________ Project / build: ________

Fill this in **straight after** the session, before discussing it with anyone.

## A. System Usability Scale (SUS)

Circle one number per statement: **1 = Strongly Disagree … 5 = Strongly Agree**.

| # | Statement | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|---|
| 1 | I think that I would like to use this system frequently. | ☐ | ☐ | ☐ | ☐ | ☐ |
| 2 | I found the system unnecessarily complex. | ☐ | ☐ | ☐ | ☐ | ☐ |
| 3 | I thought the system was easy to use. | ☐ | ☐ | ☐ | ☐ | ☐ |
| 4 | I think that I would need support to be able to use this system. | ☐ | ☐ | ☐ | ☐ | ☐ |
| 5 | I found the various functions in this system were well integrated. | ☐ | ☐ | ☐ | ☐ | ☐ |
| 6 | I thought there was too much inconsistency in this system. | ☐ | ☐ | ☐ | ☐ | ☐ |
| 7 | I would imagine that most people would learn to use this system very quickly. | ☐ | ☐ | ☐ | ☐ | ☐ |
| 8 | I found the system very cumbersome/awkward to use. | ☐ | ☐ | ☐ | ☐ | ☐ |
| 9 | I felt very confident using the system. | ☐ | ☐ | ☐ | ☐ | ☐ |
| 10 | I needed to learn a lot of things before I could get going with this system. | ☐ | ☐ | ☐ | ☐ | ☐ |

## B. Comfort check (right now)

**1 = Strongly Disagree … 5 = Strongly Agree**

| # | Statement | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|---|
| C1 | I feel nauseated or queasy. | ☐ | ☐ | ☐ | ☐ | ☐ |
| C2 | I feel dizzy or off-balance. | ☐ | ☐ | ☐ | ☐ | ☐ |
| C3 | I have eye strain or visual discomfort. | ☐ | ☐ | ☐ | ☐ | ☐ |

*This is a quick triage check for a short session, **not** a Simulator Sickness Questionnaire (SSQ).*

---

### For the facilitator — SUS scoring

* Odd items (1, 3, 5, 7, 9): score = response − 1
* Even items (2, 4, 6, 8, 10): score = 5 − response
* SUS = (sum of the 10 scores) × 2.5, giving a range of 0–100 (≈ 68 is about average)

Spreadsheet formula for raw responses in cells B2…K2 (items 1…10):
`=((B2-1)+(5-C2)+(D2-1)+(5-E2)+(F2-1)+(5-G2)+(H2-1)+(5-I2)+(J2-1)+(5-K2))*2.5`
