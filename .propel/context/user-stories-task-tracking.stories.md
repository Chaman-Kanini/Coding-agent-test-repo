# User stories: Task tracking

# User Story - US-012

## Story ID
* US-012

## Story Title
* Add, complete and delete tasks

## Story Points
* 3

## Description
* As a team member, I want to add, complete and delete tasks, so that I can track my work.

## Acceptance Criteria
* AC-1: Given the task list is open, When I add a task with a title, Then it shows in the list, open by default, and an empty title is refused with a message.
* AC-2: Given an open task in the list, When I complete it, Then it is marked done and stays in the list.
* AC-3: Given a task in the list, When I delete it, Then it is removed from the list.
* AC-4: Given the task API is running, When a client calls GET or POST /api/tasks, PATCH /api/tasks/{id}/complete or DELETE /api/tasks/{id}, Then each call does its job, each has an xunit test, and the Angular page calls them.

## Edge Cases
* An empty title is refused.

## Traceability
### Parent Epic
* EP-001

### Requirement Tags
* N/A

### Dependencies
* N/A

## Visual Design Context
- **Screen ID(s)**: N/A

## Stories

| Story ID | Title | Points | Ready |
|---|---|---|---|
| US-012 | Add, complete and delete tasks | 3 | Yes |

## Delivery order

1. US-012
