from main import Solution


def test_examples():
    test = Solution()
    assert test.twoCitySchedCost([[10, 20], [30, 200], [400, 50], [30, 20]]) == 110
    assert test.twoCitySchedCost([[259, 770], [448, 54], [926, 667], [184, 139], [840, 118], [577, 469]]) == 1859


def test_edges():
    test = Solution()
    assert test.twoCitySchedCost([[1, 100], [2, 3]]) == 4  # Both prefer A, but one has to go to B
    assert test.twoCitySchedCost([[5, 5], [5, 5]]) == 10
    assert test.twoCitySchedCost([[515, 563], [451, 713], [537, 709], [343, 819], [855, 779], [457, 60], [650, 359], [631, 42]]) == 3086
