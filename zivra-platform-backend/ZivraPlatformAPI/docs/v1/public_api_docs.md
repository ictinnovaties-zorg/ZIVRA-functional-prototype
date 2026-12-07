# Welcome to the ZIVRA Platform API & Game Data Standard

Welcome to the documentation for the **ZIVRA Platform API** and the **ZIVRA Game Data Standard (ZGDS)**.

ZGDS defines a standardized protocol for exchanging rehabilitation gameplay data between **XR rehabilitation games** and the **ZIVRA platform**. The ZIVRA Platform API provides the HTTP endpoints that allow games to send session data, performance metrics, and optional skeletal movement data to the platform.

Together, the ZGDS specification and the API enable game developers to integrate rehabilitation games with the ZIVRA Platform in a consistent and reliable way.

---

## What is ZGDS?

The **ZIVRA Game Data Standard (ZGDS)** defines how rehabilitation gameplay data should be structured and transmitted.
The standard ensures that games developed by different vendors can communicate with the platform using a **consistent, versioned schema**.

ZGDS defines the structure for:

- Rehabilitation game sessions management
- Rehabilitation game metrics
- Optional skeletal movement data (BVH)

---

## What is the ZIVRA Platform API?

The **ZIVRA Platform API** is the HTTP interface that implements the ZGDS specification.
It provides endpoints for:

- Starting and ending rehabilitation sessions
- Submitting gameplay metrics
- Uploading skeletal motion data
- Authenticating game clients

The API reference below describes each endpoint in detail, including request formats, authentication requirements, and example responses.

---

## Who This Documentation Is For

This documentation is intended for:

- **XR game developers** integrating rehabilitation games with the ZIVRA platform
- **Development teams** maintaining ZIVRA platform integrations

---

## Documentation Structure

This documentation is divided into two parts:

### ZGDS Standard

These sections explain the concepts and data structures used by the standard:

- Integration Guide
- Session Lifecycle
- Versioning
- Metrics
- Movement Data
- Error Handling
- Standard Metrics
- Compatibility Guidelines

### API Reference

The API reference below contains the full specification of the ZIVRA Platform endpoints, including:

- Authentication
- Session management
- Movement data endpoints
- Request and response schemas

# ZIVRA Game Data Standard (ZGDS)

Version: 1.0
Status: Draft

The **ZIVRA Game Data Standard (ZGDS)** defines a standardized protocol for exchanging rehabilitation gameplay data between XR rehabilitation games and the ZIVRA platform.

ZGDS enables interoperability between games developed by different vendors by defining a versioned data schema for:

- Game sessions
- Rehabilitation metrics
- Optional skeletal motion data

Version 1.0 focuses on supporting the requirements of currently integrated XR rehabilitation games while providing a foundation for future extensions.

---

# Integration Guide

Integrating a game with the ZIVRA platform follows a simple workflow.

1. Register your game with the ZIVRA platform. This can only be done by an administrator of the platofmrm. Please contact ZIVRA support to get your game registered.
2. Start a session and define which metrics will be tracked
3. Receive an `ExerciseID`
4. Send collected metrics when the session ends
5. (Optional) Upload skeletal movement data

This lifecycle ensures that rehabilitation data can be reliably stored and analyzed by the platform.

---

# Session Lifecycle

A rehabilitation session consists of four steps.

### 1. Start Session

The game starts a session and defines the metrics that will be tracked.

### 2. Platform Response

The platform returns a unique `ExerciseID`.

### 3. End Session

When the session finishes, the game submits the collected metrics using the `ExerciseID`.

### 4. Optional Movement Upload

If the game supports skeletal motion tracking, movement data may be uploaded separately and linked to the session.

---

# Versioning

ZGDS uses **semantic versioning**.

```
MAJOR.MINOR
```

Example versions:

```
1.0
2.0
3.0
```

Clients may specify the ZGDS version using the request header:

```
X-ZGDS-Version: 1.0
```

If the header is omitted, the platform defaults to **version 1.0**.

---

# Metrics

ZGDS uses a flexible **metric system** to record gameplay performance data.

Metrics are defined when a session starts and values are submitted when the session ends.

## Metric Definition

A metric definition declares which metrics a game will report during a session.

Example:

```json
{
    "name": "numberOfRepetitions",
    "type": 0
}
```

Supported metric types:

| Value | Type    | Description                 |
| ----- | ------- | --------------------------- |
| `0`   | Integer | Whole numbers               |
| `1`   | Decimal | Floating point values       |
| `2`   | Boolean | True/False values           |
| `3`   | Events  | JSON encoded event payloads |

---

## Metric Value

Metric values represent measurements collected during a session.

Example:

```json
{
    "metricName": "numberOfRepetitions",
    "value": 35
}
```

| Field        | Description                           |
| ------------ | ------------------------------------- |
| `metricName` | Name defined in the metric definition |
| `value`      | Collected measurement                 |

The value must match the metric type defined during session initialization.

---

# Movement Data

ZGDS supports optional skeletal motion data.

Movement data is uploaded separately to prevent excessively large session requests.

Supported formats:

| Format | Description                               |
| ------ | ----------------------------------------- |
| BVH    | Biovision Hierarchy motion capture format |

Movement uploads follow a two-step process:

1. Create a motion data entity
2. Upload the motion data file

---

# Error Handling

The ZIVRA platform uses **[RFC 7807 Problem Details](https://datatracker.ietf.org/doc/html/rfc7807)** for error responses.

Example:

```json
{
    "type": "validation-error",
    "title": "One or more errors occurred",
    "status": 400,
    "detail": "'numberOfRepetitions' expected Integer but received Decimal"
}
```

---

## Common Status Codes

| Status | Meaning                |
| ------ | ---------------------- |
| 400    | Validation error       |
| 401    | Unauthorized           |
| 403    | Forbidden              |
| 415    | Unsupported Media Type |

---

# Standard Metrics

ZGDS recommends standard metric names to enable cross-game analytics.

| Metric Name                    | Type    | Description                               |
| ------------------------------ | ------- | ----------------------------------------- |
| numberOfRepetitions            | Integer | Total movement cycles completed           |
| numberOfSuccessfulInteractions | Integer | Successful interactions with game objects |
| numberOfFailedInteractions     | Integer | Failed interactions with game objects     |

Games may define additional custom metrics.

---

# Compatibility Guidelines

Game developers should follow these recommendations:

1. Always include the `X-ZGDS-Version` header
2. Ignore unknown fields returned by the API
3. Avoid relying on undocumented fields
